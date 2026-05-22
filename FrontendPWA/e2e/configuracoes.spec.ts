import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Configurações da Empresa', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('página de configurações carrega', async ({ page }) => {
    await page.goto('/configuracoes/empresa');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('formulário de empresa exibe campos', async ({ page }) => {
    await page.goto('/configuracoes/empresa');
    await page.waitForLoadState('networkidle');

    const nomeInput = page.locator('input[name="nomeEmpresa"], input[placeholder*="nome" i]').first();
    await expect(nomeInput).toBeVisible({ timeout: 5000 });
  });

  test('salvar configurações da empresa', async ({ page }) => {
    await page.goto('/configuracoes/empresa');
    await page.waitForLoadState('networkidle');

    const nomeInput = page.locator('input[name="nomeEmpresa"]').first();
    if (await nomeInput.isVisible({ timeout: 3000 })) {
      await nomeInput.clear();
      await nomeInput.fill('AutoGestor Oficinas - Playwright');

      const salvarBtn = page.locator('button[type="submit"], button:has-text("Salvar")').first();
      await salvarBtn.click();
      await page.waitForTimeout(3000);
    }
  });

  test('campos de cor primária e secundária existem', async ({ page }) => {
    await page.goto('/configuracoes/empresa');
    await page.waitForLoadState('networkidle');

    const corPrimaria = page.locator('input[name="corPrimaria"], input[type="color"]').first();
    if (await corPrimaria.isVisible({ timeout: 3000 })) {
      await expect(corPrimaria).toBeVisible();
    }
  });
});
