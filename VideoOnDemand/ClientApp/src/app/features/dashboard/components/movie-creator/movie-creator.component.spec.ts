import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MovieCreatorComponent } from './movie-creator.component';

describe('MovieCreatorComponent', () => {
  let component: MovieCreatorComponent;
  let fixture: ComponentFixture<MovieCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MovieCreatorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MovieCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
