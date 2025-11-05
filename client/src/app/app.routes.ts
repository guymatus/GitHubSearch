import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';

export const routes: Routes = [
	{
		path: 'login',
		canActivate: [guestGuard],
		loadComponent: () => import('./features/auth/login/login.component').then((m) => m.LoginComponent),
		title: 'Sign In'
	},
	{
		path: 'search',
		canActivate: [authGuard],
		loadComponent: () => import('./features/search/search.component').then((m) => m.SearchComponent),
		title: 'Search Repositories'
	},
	{
		path: 'bookmarks',
		canActivate: [authGuard],
		loadComponent: () => import('./features/bookmarks/bookmarks.component').then((m) => m.BookmarksComponent),
		title: 'Bookmarks'
	},
	{
		path: '',
		pathMatch: 'full',
		redirectTo: 'search'
	},
	{
		path: '**',
		redirectTo: 'search'
	}
];
