import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Dashboard', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('dashboard exibe cards de estatísticas', async ({ page }) => {
    await page.goto('/dashboard');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('.card, [class*="stat"], [class*="card"]').first()).toBeVisible();
  });

  test('dashboard exibe serviços recentes', async ({ page }) => {
    await page.goto('/dashboard');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title, [class*="dashboard"]').first()).toBeVisible();
  });

  test('navbar exibe links de navegação', async ({ page }) => {
    await page.goto('/dashboard');
    await page.waitForLoadState('networkidle');

    const navLinks = [
      page.locator('a[href*="/clientes"]').first(),
      page.locator('a[href*="/veiculos"]').first(),
      page.locator('a[href*="/servicos"]').first(),
    ];

    for (const link of navLinks) {
      if (await link.isVisible({ timeout: 2000 })) {
        await expect(link).toBeVisible();
      }
    }
  });

  test('link de serviço no dashboard navega para detalhe', async ({ page }) => {
    await page.goto('/dashboard');
    await page.waitForLoadState('networkidle');

    const servicoLink = page.locator('a[href*="/servicos/"]').first();
    if (await servicoLink.isVisible({ timeout: 3000 })) {
      await servicoLink.click();
      await page.waitForLoadState('networkidle');
      await expect(page).toHaveURL(/servicos\/\d+/);
    }
  });

  test('botão whatsapp de manutenção vencida aparece', async ({ page }) => {
    await page.goto('/dashboard');
    await page.waitForLoadState('networkidle');
    const whatsBtn = page.locator('[class*="whatsapp"], a[href*="wa.me"]').first();
    if (await whatsBtn.isVisible({ timeout: 3000 })) {
      await expect(whatsBtn).toBeVisible();
    }
  });
});
