import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SeriesCreatorComponent } from './series-creator.component';

describe('SeriesCreatorComponent', () => {
  let component: SeriesCreatorComponent;
  let fixture: ComponentFixture<SeriesCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeriesCreatorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SeriesCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
