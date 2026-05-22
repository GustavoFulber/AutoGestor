import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { AuthGuard } from '../../../../core/guards/auth.guard';
import { AuthService } from '../../../../core/services/auth.service';

describe('AuthGuard', () => {
  let guard: AuthGuard;
  let authService: { isLoggedIn: ReturnType<typeof vi.fn> };
  let router: { navigate: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    authService = { isLoggedIn: vi.fn() };
    router = { navigate: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        AuthGuard,
        { provide: AuthService, useValue: authService },
        { provide: Router, useValue: router },
      ],
    });
    guard = TestBed.inject(AuthGuard);
  });

  it('deve ser criado', () => expect(guard).toBeTruthy());

  it('permite acesso quando usuário está logado', () => {
    authService.isLoggedIn.mockReturnValue(true);
    expect(guard.canActivate()).toBe(true);
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('redireciona para /login quando não autenticado', () => {
    authService.isLoggedIn.mockReturnValue(false);
    expect(guard.canActivate()).toBe(false);
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
