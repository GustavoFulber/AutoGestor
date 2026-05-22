import { Page } from '@playwright/test';

export const ADMIN_EMAIL = 'admin@autogestor.local';
export const ADMIN_SENHA = 'Admin123@@@';
export const BASE_URL = 'http://localhost:4200';

export async function fazerLogin(page: Page): Promise<void> {
  await page.goto('/login');
  await page.fill('input[type="email"], input[name="email"], input[placeholder*="email" i]', ADMIN_EMAIL);
  await page.fill('input[type="password"], input[name="senha"], input[placeholder*="senha" i]', ADMIN_SENHA);
  await page.click('button[type="submit"]');
  await page.waitForURL('**/dashboard', { timeout: 10000 });
}

export async function navegarPara(page: Page, rota: string): Promise<void> {
  await page.goto(rota);
  await page.waitForLoadState('networkidle', { timeout: 10000 });
}

export async function esperarToast(page: Page): Promise<void> {
  await page.waitForSelector('.toast, .alert, [class*="toast"], [class*="alert"], [class*="sucesso"], [class*="erro"]', {
    timeout: 5000,
  }).catch(() => {});
}
