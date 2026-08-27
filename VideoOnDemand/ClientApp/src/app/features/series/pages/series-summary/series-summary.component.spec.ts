import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SeriesSummaryComponent } from './series-summary.component';

describe('SeriesSummaryComponent', () => {
  let component: SeriesSummaryComponent;
  let fixture: ComponentFixture<SeriesSummaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeriesSummaryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SeriesSummaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
