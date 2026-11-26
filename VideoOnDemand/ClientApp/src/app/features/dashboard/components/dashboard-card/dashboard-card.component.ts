import { Component, Input } from '@angular/core';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-dashboard-card',
  imports: [MatIcon],
  templateUrl: './dashboard-card.component.html',
  styleUrl: './dashboard-card.component.scss'
})
export class DashboardCardComponent {
  @Input() label: string | null = null;
  @Input() subText: string | null = null;
  @Input() icon: string | null = null;
}
