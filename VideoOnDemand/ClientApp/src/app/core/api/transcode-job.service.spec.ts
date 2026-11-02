import { TestBed } from '@angular/core/testing';

import { TranscodeJobService } from './transcode-job.service';

describe('TranscodeJobService', () => {
  let service: TranscodeJobService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TranscodeJobService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
