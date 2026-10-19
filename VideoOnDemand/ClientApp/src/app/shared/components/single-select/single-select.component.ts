import {
  Component,
  computed,
  EventEmitter,
  Input,
  OnInit,
  Output,
} from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelect, MatOption } from '@angular/material/select';
import { SeasonDto } from '../../dto/season/SeasonDto';
import { min } from 'rxjs';

@Component({
  selector: 'app-single-select',
  imports: [MatFormFieldModule, MatSelect, MatOption],
  templateUrl: './single-select.component.html',
  styleUrl: './single-select.component.scss',
})
export class SingleSelectComponent implements OnInit {
  @Input() seasons!: Pick<SeasonDto, 'id' | 'title' | 'seasonNumber'>[];
  @Output() onSeasonChanged = new EventEmitter<number>();

  defaultValueId: number | null = null;
  // displayedTitle = computed(() => this.defaultValueId ? this.seasons.find(s => s.id == this.defaultValueId)?.title : "No season available")

  ngOnInit(): void {
    this.defaultValueId = this.seasons.reduce((min,current ) => current.seasonNumber < min.seasonNumber ? current : min).id
    this.onSeasonChanged.emit(this.defaultValueId);
  }

  onValueChanged(event: any) {
    console.log(event.source.value);
    this.onSeasonChanged.emit(event.source.value);
  }
}
