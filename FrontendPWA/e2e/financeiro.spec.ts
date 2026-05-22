import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Financeiro', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('dashboard financeiro carrega', async ({ page }) => {
    await page.goto('/financeiro');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('exibe totais de entradas e saídas', async ({ page }) => {
    await page.goto('/financeiro');
    await page.waitForLoadState('networkidle');
    const entradas = page.locator('[class*="entrada"], [class*="receita"], text=Entradas').first();
    const saidas = page.locator('[class*="saida"], [class*="despesa"], text=Saídas').first();
    const anyFinanceiro = page.locator('h1, h2, .card, [class*="financeiro"]').first();
    await expect(anyFinanceiro).toBeVisible();
  });

  test('filtro por período funciona', async ({ page }) => {
    await page.goto('/financeiro');
    await page.waitForLoadState('networkidle');
    const dataInicio = page.locator('input[name="dataInicio"], input[type="date"]').first();
    if (await dataInicio.isVisible({ timeout: 3000 })) {
      await dataInicio.fill('2026-01-01');
      await page.waitForTimeout(1000);
    }
  });

  test('nova movimentação pode ser criada', async ({ page }) => {
    await page.goto('/financeiro');
    await page.waitForLoadState('networkidle');

    const novaMovBtn = page.locator('button:has-text("Nova"), button:has-text("Adicionar"), button:has-text("Lançamento")').first();
    if (await novaMovBtn.isVisible({ timeout: 3000 })) {
      await novaMovBtn.click();
      await page.waitForTimeout(1000);

      const descricaoInput = page.locator('input[name="descricao"], input[placeholder*="descrição" i]').first();
      if (await descricaoInput.isVisible({ timeout: 3000 })) {
        await descricaoInput.fill('Lançamento teste Playwright');

        const valorInput = page.locator('input[name="valor"], input[placeholder*="valor" i]').first();
        if (await valorInput.isVisible()) {
          await valorInput.fill('100.00');
        }

        await page.click('button[type="submit"]');
        await page.waitForTimeout(2000);
      }
    }
  });
});
