export interface LoginRequest {
  email: string;
  password: string;
}
export interface AuthResponse {
  token: string;
  expiresA: string;
  mustChangePassword: boolean;
}