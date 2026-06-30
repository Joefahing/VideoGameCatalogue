import { Routes } from '@angular/router';
import { BrowsePage } from './pages/browse/browse.page';
import { BrowseEditPage } from './pages/browse-edit-page/browse-edit-page';

export const routes: Routes = [
	{path: '', redirectTo: 'browse', pathMatch: 'full'},
	{path: 'browse', component: BrowsePage},
	{path: 'browse/:id/edit', component: BrowseEditPage},
	{path: '**', redirectTo: 'browse'}
];
