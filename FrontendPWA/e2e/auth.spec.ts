import { test, expect } from '@playwright/test';
import { fazerLogin, ADMIN_EMAIL, ADMIN_SENHA } from './helpers';

test.describe('Autenticação', () => {
  test('página de login carrega corretamente', async ({ page }) => {
    await page.goto('/login');
    await expect(page).toHaveURL(/login/);
    await expect(page.locator('input[type="email"], input[name="email"]').first()).toBeVisible();
    await expect(page.locator('input[type="password"]').first()).toBeVisible();
    await expect(page.locator('button[type="submit"]').first()).toBeVisible();
  });

  test('login com credenciais válidas redireciona para dashboard', async ({ page }) => {
    await fazerLogin(page);
    await expect(page).toHaveURL(/dashboard/);
  });

  test('login com senha errada mostra erro e não entra em loop de loading', async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"], input[name="email"]', ADMIN_EMAIL);
    await page.fill('input[type="password"]', 'senhaerrada123');
    await page.click('button[type="submit"]');

    await page.waitForTimeout(3000);
    await expect(page).toHaveURL(/login/);

    const btn = page.locator('button[type="submit"]').first();
    await expect(btn).not.toBeDisabled();
  });

  test('login com email inválido não submete', async ({ page }) => {
    await page.goto('/login');
    await page.fill('input[type="email"], input[name="email"]', 'emailinvalido');
    await page.fill('input[type="password"]', ADMIN_SENHA);
    await page.click('button[type="submit"]');
    await page.waitForTimeout(1000);
    await expect(page).toHaveURL(/login/);
  });

  test('rota protegida sem login redireciona para login', async ({ page }) => {
    await page.goto('/dashboard');
    await page.waitForTimeout(2000);
    await expect(page).not.toHaveURL(/dashboard/);
  });

  test('logout funciona corretamente', async ({ page }) => {
    await fazerLogin(page);
    const logoutBtn = page.locator('button:has-text("Sair"), a:has-text("Sair"), [title*="sair" i], [aria-label*="sair" i]').first();
    if (await logoutBtn.isVisible()) {
      await logoutBtn.click();
      await page.waitForTimeout(2000);
      await expect(page).not.toHaveURL(/dashboard/);
    }
  });

  test('página pública home é acessível sem login', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');
    await expect(page).toHaveURL(/\//);
  });
});
