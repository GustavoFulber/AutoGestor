import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { PublicGuard } from '../../../../core/guards/public.guard';
import { AuthService } from '../../../../core/services/auth.service';

describe('PublicGuard', () => {
  let guard: PublicGuard;
  let authService: { isLoggedIn: ReturnType<typeof vi.fn> };
  let router: { navigate: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    authService = { isLoggedIn: vi.fn() };
    router = { navigate: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        PublicGuard,
        { provide: AuthService, useValue: authService },
        { provide: Router, useValue: router },
      ],
    });
    guard = TestBed.inject(PublicGuard);
  });

  it('deve ser criado', () => expect(guard).toBeTruthy());

  it('redireciona para /dashboard quando usuário já está logado', () => {
    authService.isLoggedIn.mockReturnValue(true);
    expect(guard.canActivate()).toBe(false);
    expect(router.navigate).toHaveBeenCalledWith(['/dashboard']);
  });

  it('permite acesso à rota pública quando não está logado', () => {
    authService.isLoggedIn.mockReturnValue(false);
    expect(guard.canActivate()).toBe(true);
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
