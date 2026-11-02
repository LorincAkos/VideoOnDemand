import { Component, computed, input } from '@angular/core';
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

  item = input.required<CatalogDto>();
  readonly fallbackImage = 'assets/images/media-placeholder.jpg';

  releaseDate = computed(() => {
    return toDate(this.item().releaseDate)
  })
  constructor(private router: Router,
    private readonly route: ActivatedRoute,) { }
  showDetails(id: number | undefined) {
    if (!id) {
      //404 error
      return;
    }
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
