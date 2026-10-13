import { Component } from '@angular/core';
import { MovieCreatorComponent } from '../../components/movie-creator/movie-creator.component';
import { SeriesCreatorComponent } from '../../components/series-creator/series-creator.component';
import { TitleType } from '../../../../shared/enums/TitleType';

@Component({
  selector: 'app-media-creator',
  imports: [MovieCreatorComponent, SeriesCreatorComponent],
  templateUrl: './media-creator.component.html',
  styleUrl: './media-creator.component.scss'
})
export class MediaCreatorComponent {
  TitleType = TitleType;
  selectedType : TitleType = this.TitleType.None;


  changeSelection(type: TitleType){
    this.selectedType = type;
  }
  }
