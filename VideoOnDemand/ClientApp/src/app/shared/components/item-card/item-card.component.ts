import { Component, computed, inject, input } from '@angular/core';
import { toDate } from '../../utils/utils';
import { Router, ActivatedRoute } from '@angular/router';
import { DatePipe } from '@angular/common';
import { TitleType } from '../../enums/TitleType';
import { CatalogDto } from '../../dto/catalog/CatalogDto';

@Component({
  selector: 'app-item-card',
  imports: [DatePipe],
  templateUrl: './item-card.component.html',
  styleUrl: './item-card.component.scss'
})
export class ItemCardComponent {
  
  private readonly router = inject(Router)
  item = input.required<CatalogDto>();
  readonly fallbackImage = 'assets/images/media-placeholder.jpg';

  releaseDate = computed(() => {
    return toDate(this.item().releaseDate)
  })
  
  showDetails(id: number | undefined) {
    
    if (this.item().type === TitleType.Movie) {
      this.router.navigate(['movie/details/' + id]);
      return
    }
    if (this.item().type === TitleType.Series) {
      this.router.navigate(['series/' + id + '/details']);
      return
    }
  }
}
