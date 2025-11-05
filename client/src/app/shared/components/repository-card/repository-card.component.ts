import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Repository } from '../../../core/models/repository.model';

@Component({
  selector: 'app-repository-card',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule, MatTooltipModule],
  templateUrl: './repository-card.component.html',
  styleUrl: './repository-card.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RepositoryCardComponent {
  @Input({ required: true }) repository!: Repository;
  @Input() bookmarked = false;

  @Output() bookmark = new EventEmitter<Repository>();
  @Output() removeBookmark = new EventEmitter<Repository>();
  @Output() open = new EventEmitter<Repository>();

  bookmarkClicked(): void {
    if (this.bookmarked) {
      this.removeBookmark.emit(this.repository);
    } else {
      this.bookmark.emit(this.repository);
    }
  }

  openClicked(): void {
    this.open.emit(this.repository);
  }
}
