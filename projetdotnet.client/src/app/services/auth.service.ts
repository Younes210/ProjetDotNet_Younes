// src/app/services/auth.service.ts

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { User, UserRole } from '../models/user.model';

interface AuthResultDto {
  token: string;
  email: string;
  name: string;
  role: string; // "Client" | "Organisateur" | "Admin"
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly apiUrl = 'http://localhost:5295/api/auth';

  private currentUserSubject = new BehaviorSubject<User | null>(this.loadUserFromStorage());
  currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) { }

  login(email: string, password: string): Observable<AuthResultDto> {
    return this.http
      .post<AuthResultDto>(`${this.apiUrl}/login`, { email, password })
      .pipe(tap(res => this.saveAuthResult(res)));
  }

  register(name: string, email: string, password: string): Observable<AuthResultDto> {
    return this.http
      .post<AuthResultDto>(`${this.apiUrl}/register`, { name, email, password })
      .pipe(tap(res => this.saveAuthResult(res)));
  }

  logout(): void {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('auth_email');
    localStorage.removeItem('auth_name');
    localStorage.removeItem('auth_role');
    this.currentUserSubject.next(null);
  }

  get token(): string | null {
    return localStorage.getItem('auth_token');
  }

  get isLoggedIn(): boolean {
    return !!this.token;
  }

  get role(): UserRole | null {
    const r = localStorage.getItem('auth_role');
    if (!r) return null;
    if (r === 'Admin' || r === 'Organisateur' || r === 'Client') {
      return r;
    }
    return null;
  }

  get isAdmin(): boolean {
    return this.role === 'Admin';
  }

  get isOrganisateur(): boolean {
    return this.role === 'Organisateur';
  }

  get isClient(): boolean {
    return this.role === 'Client';
  }

  private saveAuthResult(res: AuthResultDto): void {
    localStorage.setItem('auth_token', res.token);
    localStorage.setItem('auth_email', res.email);
    localStorage.setItem('auth_name', res.name);
    localStorage.setItem('auth_role', res.role);

    const user: User = {
      email: res.email,
      name: res.name,
      role: res.role as UserRole
    };

    this.currentUserSubject.next(user);
  }

  private loadUserFromStorage(): User | null {
    const token = localStorage.getItem('auth_token');
    const email = localStorage.getItem('auth_email');
    const name = localStorage.getItem('auth_name');
    const role = localStorage.getItem('auth_role');

    if (!token || !email || !name || !role) {
      return null;
    }

    if (role !== 'Client' && role !== 'Organisateur' && role !== 'Admin') {
      return null;
    }

    return {
      email,
      name,
      role: role as UserRole
    };
  }
}
