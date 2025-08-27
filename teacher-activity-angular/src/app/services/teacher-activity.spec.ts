import { TestBed } from '@angular/core/testing';

import { TeacherActivity } from './teacher-activity';

describe('TeacherActivity', () => {
  let service: TeacherActivity;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TeacherActivity);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
