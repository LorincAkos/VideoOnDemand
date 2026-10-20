import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TranscodeListComponent } from './transcode-list.component';

describe('TranscodeListComponent', () => {
  let component: TranscodeListComponent;
  let fixture: ComponentFixture<TranscodeListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TranscodeListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TranscodeListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
