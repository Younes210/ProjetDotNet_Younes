// src/app/models/user.model.ts

export type UserRole = 'Client' | 'Organisateur' | 'Admin';

export interface User {
  id?: number;
  name: string;
  email: string;
  role: UserRole;
}
