import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Repository } from '../models/repository.model';

@Injectable({ providedIn: 'root' })
export class BookmarkService {
  private readonly baseUrl = `${environment.apiUrl}/bookmarks`;
  private readonly bookmarksSubject = new BehaviorSubject<Repository[]>([]);
  readonly bookmarks$ = this.bookmarksSubject.asObservable();
  private loaded = false;

  constructor(private readonly http: HttpClient) {}

  load(force = false): Observable<Repository[]> {
    if (!this.loaded || force) {
      return this.http.get<Repository[]>(this.baseUrl).pipe(
        tap((bookmarks) => {
          this.bookmarksSubject.next(bookmarks);
          this.loaded = true;
        })
      );
    }

    return this.bookmarks$;
  }

  add(repository: Repository): Observable<Repository[]> {
    return this.http.post<Repository[]>(this.baseUrl, repository).pipe(
      tap((bookmarks) => {
        this.bookmarksSubject.next(bookmarks);
        this.loaded = true;
      })
    );
  }

  remove(repositoryId: number): Observable<Repository[]> {
    return this.http.delete<Repository[]>(`${this.baseUrl}/${repositoryId}`).pipe(
      tap((bookmarks) => {
        this.bookmarksSubject.next(bookmarks);
        this.loaded = true;
      })
    );
  }
}
