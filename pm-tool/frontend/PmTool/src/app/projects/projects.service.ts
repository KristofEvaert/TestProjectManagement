import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface Project {
  id: number;
  name: string;
  description?: string;
  status: string;
  startDate?: string | null;
  dueDate?: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class ProjectsService {
  private http = inject(HttpClient);
  private readonly baseUrl = '/api/projects';

  getAll() {
    return this.http.get<Project[]>(this.baseUrl);
  }
}
