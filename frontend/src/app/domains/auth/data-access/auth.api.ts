import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { API_URL } from '../../../core/config/api.config';
import { Sesion, UsuarioSesion } from '../../../core/auth/auth.store';

interface LoginResponse {
  token: string;
  expiraEn: string;
  usuario: UsuarioSesion;
}

@Injectable({ providedIn: 'root' })
export class AuthApi {
  private readonly http = inject(HttpClient);
  private readonly url = inject(API_URL);

  login(usuario: string, contrasena: string): Observable<Sesion> {
    return this.http
      .post<LoginResponse>(`${this.url}/auth/login`, { usuario, contrasena })
      .pipe(map((r) => ({ token: r.token, expiraEn: Date.parse(r.expiraEn), usuario: r.usuario })));
  }
}