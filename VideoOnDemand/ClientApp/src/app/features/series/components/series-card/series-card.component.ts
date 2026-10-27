import { Component, computed, input, Input } from '@angular/core';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { Router, ActivatedRoute } from '@angular/router';
import { toDate } from '../../../../shared/utils/utils';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-series-card',
  imports: [DatePipe],
  templateUrl: './series-card.component.html',
  styleUrl: './series-card.component.scss'
})
export class SeriesCardComponent {
  @Input() seriesInfo?: SeriesDto;
  series = input.required<SeriesDto>();
  readonly fallbackImage = 'assets/images/media-placeholder.jpg';

  releaseDate = computed( () => {
    return toDate(this.series().releaseDate)
  })
  constructor(private router: Router,
    private readonly route: ActivatedRoute,) { }

  showDetails(id: number | undefined) {
    if (id === null) {
      //404 error
      return;
    }
    console.log(id)
    this.router.navigate(['series/' +id + '/details']);

  }
}
