import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MediaAssetListComponent } from './media-asset-list.component';

describe('MediaAssetListComponent', () => {
  let component: MediaAssetListComponent;
  let fixture: ComponentFixture<MediaAssetListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MediaAssetListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MediaAssetListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
