import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Repository } from '../../core/models/repository.model';
import { BookmarkService } from '../../core/services/bookmark.service';
import { RepositoryCardComponent } from '../../shared/components/repository-card/repository-card.component';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-bookmarks',
  standalone: true,
  imports: [CommonModule, MatSnackBarModule, RepositoryCardComponent],
  templateUrl: './bookmarks.component.html',
  styleUrl: './bookmarks.component.scss'
})
export class BookmarksComponent implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  bookmarks: Repository[] = [];

  constructor(private readonly bookmarkService: BookmarkService, private readonly snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.bookmarkService.bookmarks$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((bookmarks) => (this.bookmarks = bookmarks));

    this.bookmarkService
      .load()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: () => this.snackBar.open('Could not load bookmarks.', 'Dismiss', { duration: 3000 })
      });
  }

  open(repository: Repository): void {
    window.open(repository.htmlUrl, '_blank', 'noopener');
  }

  remove(repository: Repository): void {
    this.bookmarkService.remove(repository.id).subscribe({
      next: () => this.snackBar.open('Bookmark removed.', undefined, { duration: 3000 }),
      error: () => this.snackBar.open('Could not remove bookmark.', 'Dismiss', { duration: 3000 })
    });
  }
}
