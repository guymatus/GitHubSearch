export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAtUtc: string;
  email: string;
  displayName: string;
}

export interface AuthState {
  token: string;
  expiresAtUtc: string;
  email: string;
  displayName: string;
}
