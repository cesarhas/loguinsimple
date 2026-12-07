import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AppConfigService } from '../config/app-config.service';
import { Categorias } from '../models/Categorias';
import { Lookup } from '../models/lookup';
 
@Injectable({ providedIn: 'root' })
export class CategoriasService {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(AppConfigService).apiUrl}/api/categorias`;
 
  list(): Observable<Categorias[]> { return this.http.get<Categorias[]>(this.url); }
  get(id: number): Observable<Categorias> { return this.http.get<Categorias>(`${this.url}/${id}`); }
  create(item: Categorias): Observable<Categorias> { return this.http.post<Categorias>(this.url, item); }
  update(id: number, item: Categorias): Observable<Categorias> { return this.http.put<Categorias>(`${this.url}/${id}`, item); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
  lookup(): Observable<Lookup[]> { return this.http.get<Lookup[]>(`${this.url}/lookup`); }
}