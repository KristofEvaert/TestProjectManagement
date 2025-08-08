import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProjectsService, Project } from '../projects.service';

@Component({
  selector: 'app-projects-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <h2>Projects</h2>
    <div *ngIf="projects().length === 0">No projects yet.</div>
    <ul>
      <li *ngFor="let p of projects()">{{ p.name }} - {{ p.status }}</li>
    </ul>
  `,
})
export class ProjectsListComponent {
  private service = inject(ProjectsService);
  projects = signal<Project[]>([]);

  constructor() {
    this.service.getAll().subscribe((data) => this.projects.set(data));
  }
}
