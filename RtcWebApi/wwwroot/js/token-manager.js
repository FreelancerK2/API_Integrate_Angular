/**
 * Token Manager for RTC Web API
 * Handles JWT access tokens and refresh tokens automatically
 */
class TokenManager {
    constructor(baseUrl = 'https://localhost:7181') {
        this.baseUrl = baseUrl;
        this.accessToken = localStorage.getItem('accessToken');
        this.refreshToken = localStorage.getItem('refreshToken');
        this.isRefreshing = false;
        this.failedQueue = [];
        
        // Process failed requests queue
        this.processQueue = (error, token = null) => {
            this.failedQueue.forEach(({ resolve, reject }) => {
                if (error) {
                    reject(error);
                } else {
                    resolve(token);
                }
            });
            this.failedQueue = [];
        };
    }

    /**
     * Get a valid access token, refreshing if necessary
     */
    async getValidToken() {
        if (!this.accessToken || !this.refreshToken) {
            throw new Error('No tokens available - please log in');
        }

        // Check if token is about to expire (within 5 minutes)
        if (this.isTokenExpiringSoon()) {
            return this.refreshTokens();
        }

        return this.accessToken;
    }

    /**
     * Check if the current access token is expiring soon
     */
    isTokenExpiringSoon() {
        if (!this.accessToken) return true;

        try {
            const payload = this.decodeToken(this.accessToken);
            const expiryTime = payload.exp * 1000; // Convert to milliseconds
            const fiveMinutesFromNow = Date.now() + (5 * 60 * 1000);
            return expiryTime < fiveMinutesFromNow;
        } catch (error) {
            console.warn('Failed to decode token:', error);
            return true;
        }
    }

    /**
     * Decode JWT token without verification
     */
    decodeToken(token) {
        try {
            const base64Url = token.split('.')[1];
            const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
            const jsonPayload = decodeURIComponent(atob(base64).split('').map(function(c) {
                return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
            }).join(''));
            return JSON.parse(jsonPayload);
        } catch (error) {
            throw new Error('Invalid token format');
        }
    }

    /**
     * Refresh access and refresh tokens
     */
    async refreshTokens() {
        if (this.isRefreshing) {
            // If already refreshing, queue this request
            return new Promise((resolve, reject) => {
                this.failedQueue.push({ resolve, reject });
            });
        }

        this.isRefreshing = true;

        try {
            // Clean the refresh token (remove quotes if present)
            let cleanRefreshToken = this.refreshToken;
            if (cleanRefreshToken && cleanRefreshToken.startsWith('"') && cleanRefreshToken.endsWith('"')) {
                cleanRefreshToken = cleanRefreshToken.substring(1, cleanRefreshToken.length - 2);
            }

            const response = await fetch(`${this.baseUrl}/api/auth/auth/refresh-token`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    refreshToken: cleanRefreshToken
                })
            });

            if (!response.ok) {
                const errorData = await response.json();
                throw new Error(errorData.message || 'Refresh token failed');
            }

            const data = await response.json();
            
            if (data.success) {
                this.accessToken = data.token;
                this.refreshToken = data.refreshToken;
                localStorage.setItem('accessToken', data.token);
                localStorage.setItem('refreshToken', data.refreshToken);
                
                this.processQueue(null, data.token);
                return data.token;
            } else {
                throw new Error(data.message || 'Refresh token failed');
            }
        } catch (error) {
            this.processQueue(error, null);
            this.clearTokens();
            throw error;
        } finally {
            this.isRefreshing = false;
        }
    }

    /**
     * Clear all stored tokens
     */
    clearTokens() {
        this.accessToken = null;
        this.refreshToken = null;
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
    }

    /**
     * Check if user is authenticated
     */
    isAuthenticated() {
        return !!(this.accessToken && this.refreshToken);
    }

    /**
     * Get user information from token
     */
    getUserInfo() {
        if (!this.accessToken) return null;

        try {
            const payload = this.decodeToken(this.accessToken);
            return {
                userId: payload.userId,
                email: payload.email,
                firstName: payload.firstName,
                lastName: payload.lastName,
                roles: payload.role ? [payload.role] : []
            };
        } catch (error) {
            console.warn('Failed to get user info from token:', error);
            return null;
        }
    }
}

/**
 * API Client with automatic token management
 */
class ApiClient {
    constructor(baseUrl = 'https://localhost:7181') {
        this.baseUrl = baseUrl;
        this.tokenManager = new TokenManager(baseUrl);
    }

    /**
     * Make an authenticated API request
     */
    async request(url, options = {}) {
        try {
            const token = await this.tokenManager.getValidToken();
            
            const response = await fetch(url, {
                ...options,
                headers: {
                    ...options.headers,
                    'Authorization': `Bearer ${token}`
                }
            });

            if (response.status === 401) {
                // Token might be invalid, try to refresh and retry once
                try {
                    await this.tokenManager.refreshTokens();
                    const newToken = await this.tokenManager.getValidToken();
                    
                    return fetch(url, {
                        ...options,
                        headers: {
                            ...options.headers,
                            'Authorization': `Bearer ${newToken}`
                        }
                    });
                } catch (refreshError) {
                    // Refresh failed, redirect to login
                    this.redirectToLogin();
                    throw refreshError;
                }
            }

            return response;
        } catch (error) {
            if (error.message.includes('No tokens available') || 
                error.message.includes('Refresh token failed')) {
                this.redirectToLogin();
            }
            throw error;
        }
    }

    /**
     * GET request
     */
    async get(url, options = {}) {
        const response = await this.request(url, { ...options, method: 'GET' });
        return response.json();
    }

    /**
     * POST request
     */
    async post(url, data, options = {}) {
        const response = await this.request(url, {
            ...options,
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                ...options.headers
            },
            body: JSON.stringify(data)
        });
        return response.json();
    }

    /**
     * PUT request
     */
    async put(url, data, options = {}) {
        const response = await this.request(url, {
            ...options,
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                ...options.headers
            },
            body: JSON.stringify(data)
        });
        return response.json();
    }

    /**
     * DELETE request
     */
    async delete(url, options = {}) {
        const response = await this.request(url, { ...options, method: 'DELETE' });
        return response.json();
    }

    /**
     * Redirect to login page
     */
    redirectToLogin() {
        // Clear tokens
        this.tokenManager.clearTokens();
        
        // Redirect to login page
        const currentPath = window.location.pathname + window.location.search;
        const loginUrl = `/login?redirect=${encodeURIComponent(currentPath)}`;
        window.location.href = loginUrl;
    }

    /**
     * Login user
     */
    async login(email, password) {
        try {
            const response = await fetch(`${this.baseUrl}/api/auth/auth/login`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ email, password })
            });

            const data = await response.json();

            if (data.success) {
                // Store tokens
                this.tokenManager.accessToken = data.token;
                this.tokenManager.refreshToken = data.refreshToken;
                localStorage.setItem('accessToken', data.token);
                localStorage.setItem('refreshToken', data.refreshToken);

                return data;
            } else {
                throw new Error(data.message || 'Login failed');
            }
        } catch (error) {
            throw error;
        }
    }

    /**
     * Logout user
     */
    async logout() {
        try {
            if (this.tokenManager.refreshToken) {
                await this.post(`${this.baseUrl}/api/auth/auth/logout`, {
                    refreshToken: this.tokenManager.refreshToken
                });
            }
        } catch (error) {
            console.warn('Logout request failed:', error);
        } finally {
            this.tokenManager.clearTokens();
        }
    }

    /**
     * Get user profile
     */
    async getProfile() {
        return this.get(`${this.baseUrl}/api/auth/auth/profile`);
    }

    /**
     * Update user profile
     */
    async updateProfile(profileData) {
        return this.put(`${this.baseUrl}/api/auth/auth/profile`, profileData);
    }

    /**
     * Change password
     */
    async changePassword(currentPassword, newPassword, confirmPassword) {
        return this.post(`${this.baseUrl}/api/auth/auth/change-password`, {
            currentPassword,
            newPassword,
            confirmNewPassword: confirmPassword
        });
    }
}

// Export for use in modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { TokenManager, ApiClient };
}

// Make available globally
window.TokenManager = TokenManager;
window.ApiClient = ApiClient;
