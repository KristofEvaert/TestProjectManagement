import { Routes } from '@angular/router';
import { ProjectsListComponent } from './projects/projects-list/projects-list.component';

export const routes: Routes = [
  { path: '', redirectTo: 'projects', pathMatch: 'full' },
  { path: 'projects', component: ProjectsListComponent },
];
