import { apiClient } from '../api/client';
import { ENDPOINTS } from '../api/endpoints';
import type { AuthData, LoginCredentials, RegisterCredentials, User } from '../api/types/user';

export const authService = {
  async login(credentials: LoginCredentials): Promise<AuthData> {
    const payload = new URLSearchParams();
    payload.append('email', credentials.email);
    payload.append('senha', credentials.senha);

    const response = await apiClient.post<{
      success: boolean;
      data: {
        user: User;
        tokens: {
          accessToken: string;
          refreshToken: string;
          expiresIn: number;
        };
      };
    }>(ENDPOINTS.auth.login, payload.toString(), {
      headers: {
        'Content-Type': 'application/x-www-form-urlencoded',
      },
    });

    const { user, tokens } = response.data.data;
    return { user, token: tokens.accessToken };
  },

  async register(data: RegisterCredentials): Promise<AuthData> {
    const payload = new URLSearchParams();
    payload.append('nome', data.nome);
    payload.append('email', data.email);
    payload.append('senha', data.senha);
    if (data.telefone) {
      payload.append('telefone', data.telefone);
    }
    if (typeof data.role !== 'undefined') {
      payload.append('role', String(data.role));
    }

    const response = await apiClient.post<{
      success: boolean;
      data: {
        user: User;
        tokens?: {
          accessToken: string;
          refreshToken: string;
          expiresIn: number;
        };
      };
    }>(ENDPOINTS.auth.register, payload.toString(), {
      headers: {
        'Content-Type': 'application/x-www-form-urlencoded',
      },
    });

    const { user, tokens } = response.data.data;
    // Se o registro não retornar token, use string vazia
    return { user, token: tokens?.accessToken || '' };
  },

  async getProfile(): Promise<User> {
    const response = await apiClient.get<{ success: boolean; data: User }>(ENDPOINTS.auth.profile);
    return response.data.data;
  },
};