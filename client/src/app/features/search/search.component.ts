import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RepositoryCardComponent } from '../../shared/components/repository-card/repository-card.component';
import { Repository } from '../../core/models/repository.model';
import { RepositoryService } from '../../core/services/repository.service';
import { BookmarkService } from '../../core/services/bookmark.service';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSnackBarModule,
    MatProgressBarModule,
    MatCardModule,
    MatChipsModule,
    RepositoryCardComponent
  ],
  templateUrl: './search.component.html',
  styleUrl: './search.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SearchComponent implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  readonly searchForm = this.formBuilder.group({
    query: this.formBuilder.nonNullable.control('', [Validators.required, Validators.minLength(2)])
  });
  readonly queryControl = this.searchForm.controls.query;

  repositories: Repository[] = [];
  bookmarkedIds = new Set<number>();
  isSearching = false;
  hasSearched = false;
  readonly quickFilters = ['Angular', 'Machine Learning', 'DevOps', 'OpenAI', 'Design Systems'] as const;

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly repositoryService: RepositoryService,
    private readonly bookmarkService: BookmarkService,
    private readonly snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.bookmarkService.bookmarks$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((bookmarks) => {
        this.bookmarkedIds = new Set(bookmarks.map((b) => b.id));
      });
    this.bookmarkService
      .load()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: () =>
          this.snackBar.open('Could not load bookmarks.', 'Dismiss', {
            duration: 4000
          })
      });
  }

  submit(): void {
    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      return;
    }

    const query = this.queryControl.value.trim();
    if (!query) {
      return;
    }

    this.isSearching = true;
    this.hasSearched = true;
    this.repositoryService
      .search(query)
      .pipe(
        finalize(() => {
          this.isSearching = false;
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (repos) => {
          this.repositories = repos;
          if (!repos.length) {
            this.snackBar.open('No repositories found. Try another keyword.', 'Dismiss', {
              duration: 4000
            });
          }
        },
        error: () => {
          this.snackBar.open('Search failed. Please try again.', 'Dismiss', {
            duration: 4000
          });
        }
      });
  }

  applyQuickFilter(filter: (typeof this.quickFilters)[number]): void {
    if (this.isSearching) {
      return;
    }

    this.queryControl.setValue(filter);
    this.submit();
  }

  bookmark(repository: Repository): void {
    this.bookmarkService
      .add(repository)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.snackBar.open('Repository bookmarked.', undefined, { duration: 3000 }),
        error: (error) => {
          const message = error.status === 409 ? 'Repository already bookmarked.' : 'Could not bookmark repository.';
          this.snackBar.open(message, 'Dismiss', { duration: 4000 });
        }
      });
  }

  removeBookmark(repository: Repository): void {
    this.bookmarkService
      .remove(repository.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.snackBar.open('Bookmark removed.', undefined, { duration: 3000 }),
        error: () => this.snackBar.open('Could not remove bookmark.', 'Dismiss', { duration: 4000 })
      });
  }

  open(repository: Repository): void {
    window.open(repository.htmlUrl, '_blank', 'noopener');
  }

  trackByRepositoryId(_index: number, repository: Repository): number {
    return repository.id;
  }
}
