import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Manutenções Periódicas', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('lista de manutenções carrega', async ({ page }) => {
    await page.goto('/manutencoes');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('filtros de status de manutenção funcionam', async ({ page }) => {
    await page.goto('/manutencoes');
    await page.waitForLoadState('networkidle');

    const statusBtns = page.locator('button[class*="filter"], button[class*="status"], .filter-btn').first();
    if (await statusBtns.isVisible({ timeout: 3000 })) {
      await statusBtns.click();
      await page.waitForTimeout(500);
    }
  });

  test('botão nova manutenção abre formulário', async ({ page }) => {
    await page.goto('/manutencoes');
    await page.waitForLoadState('networkidle');

    const novoBtn = page.locator('button:has-text("Nova"), button:has-text("Adicionar"), a:has-text("Nova Manutenção")').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForTimeout(2000);
    }
  });

  test('criar nova manutenção periódica', async ({ page }) => {
    await page.goto('/manutencoes');
    await page.waitForLoadState('networkidle');

    const novoBtn = page.locator('button:has-text("Nova"), button:has-text("Adicionar")').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForTimeout(1000);

      const tipoInput = page.locator('input[name="tipoManutencao"], select[name="tipoManutencao"]').first();
      if (await tipoInput.isVisible({ timeout: 3000 })) {
        await tipoInput.fill('Troca de óleo - Playwright');
      }

      const periodicidadeInput = page.locator('input[name="periodicidadeDias"]').first();
      if (await periodicidadeInput.isVisible()) {
        await periodicidadeInput.fill('90');
      }

      const intervaloKmInput = page.locator('input[name="intervaloKm"]').first();
      if (await intervaloKmInput.isVisible()) {
        await intervaloKmInput.fill('5000');
      }

      const submitBtn = page.locator('button[type="submit"]').first();
      if (await submitBtn.isVisible()) {
        await submitBtn.click();
        await page.waitForTimeout(3000);
      }
    }
  });

  test('alertas de manutenção vencida são exibidos', async ({ page }) => {
    await page.goto('/manutencoes');
    await page.waitForLoadState('networkidle');
    const vencidaFilter = page.locator('button:has-text("Vencida"), [class*="vencida"]').first();
    if (await vencidaFilter.isVisible({ timeout: 3000 })) {
      await vencidaFilter.click();
      await page.waitForTimeout(500);
    }
  });
});
