import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Repository } from '../models/repository.model';

@Injectable({ providedIn: 'root' })
export class RepositoryService {
  private readonly baseUrl = `${environment.apiUrl}/repositories`;

  constructor(private readonly http: HttpClient) {}

  search(query: string): Observable<Repository[]> {
    const params = new HttpParams().set('query', query);
    return this.http.get<Repository[]>(`${this.baseUrl}/search`, { params });
  }
}
