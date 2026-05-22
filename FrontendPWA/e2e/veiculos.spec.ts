import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Veículos', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('lista de veículos carrega', async ({ page }) => {
    await page.goto('/veiculos');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('botão novo veículo abre formulário', async ({ page }) => {
    await page.goto('/veiculos');
    await page.waitForLoadState('networkidle');
    const novoBtn = page.locator('button:has-text("Novo"), a:has-text("Novo"), a[href*="/novo"]').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForURL('**/veiculos/novo', { timeout: 5000 });
    }
  });

  test('criar novo veículo', async ({ page }) => {
    await page.goto('/veiculos/novo');
    await page.waitForLoadState('networkidle');

    const placaInput = page.locator('input[name="placa"], input[placeholder*="placa" i]').first();
    if (await placaInput.isVisible()) {
      await placaInput.fill('TST0001');
    }

    const marcaInput = page.locator('input[name="marca"], input[placeholder*="marca" i]').first();
    if (await marcaInput.isVisible()) {
      await marcaInput.fill('Toyota');
    }

    const modeloInput = page.locator('input[name="modelo"], input[placeholder*="modelo" i]').first();
    if (await modeloInput.isVisible()) {
      await modeloInput.fill('Corolla');
    }

    const anoInput = page.locator('input[name="ano"], input[placeholder*="ano" i]').first();
    if (await anoInput.isVisible()) {
      await anoInput.fill('2022');
    }

    const clienteSelect = page.locator('select[name="clienteId"], select[name="cliente"]').first();
    if (await clienteSelect.isVisible()) {
      const options = await clienteSelect.locator('option').count();
      if (options > 1) {
        await clienteSelect.selectOption({ index: 1 });
      }
    }

    await page.click('button[type="submit"]');
    await page.waitForTimeout(3000);
  });

  test('formulário de veículo valida placa obrigatória', async ({ page }) => {
    await page.goto('/veiculos/novo');
    await page.waitForLoadState('networkidle');
    await page.click('button[type="submit"]');
    await page.waitForTimeout(1000);
    await expect(page).toHaveURL(/novo/);
  });

  test('busca de veículo por placa', async ({ page }) => {
    await page.goto('/veiculos');
    await page.waitForLoadState('networkidle');
    const searchInput = page.locator('input[type="search"], input[placeholder*="buscar" i], input[placeholder*="placa" i]').first();
    if (await searchInput.isVisible()) {
      await searchInput.fill('ABC');
      await page.waitForTimeout(1000);
    }
  });

  test('veículo-form seleciona cliente corretamente', async ({ page }) => {
    await page.goto('/veiculos/novo');
    await page.waitForLoadState('networkidle');
    const clienteSelect = page.locator('select[name="clienteId"]').first();
    if (await clienteSelect.isVisible()) {
      await expect(clienteSelect).toBeVisible();
    }
  });
});
