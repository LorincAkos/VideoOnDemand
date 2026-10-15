import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SeriesEditorComponent } from './series-editor.component';

describe('SeriesEditorComponent', () => {
  let component: SeriesEditorComponent;
  let fixture: ComponentFixture<SeriesEditorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeriesEditorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SeriesEditorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
