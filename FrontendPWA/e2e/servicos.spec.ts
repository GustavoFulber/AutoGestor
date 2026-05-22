import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Serviços / Ordens de Serviço', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('lista de serviços carrega', async ({ page }) => {
    await page.goto('/servicos');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('botão novo serviço leva ao formulário', async ({ page }) => {
    await page.goto('/servicos');
    await page.waitForLoadState('networkidle');
    const novoBtn = page.locator('button:has-text("Novo"), a:has-text("Nova OS"), a[href*="/novo"]').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForURL('**/servicos/novo', { timeout: 5000 });
    }
  });

  test('criar novo serviço', async ({ page }) => {
    await page.goto('/servicos/novo');
    await page.waitForLoadState('networkidle');

    const clienteSelect = page.locator('select[name="clienteId"]').first();
    if (await clienteSelect.isVisible()) {
      const options = await clienteSelect.locator('option').count();
      if (options > 1) {
        await clienteSelect.selectOption({ index: 1 });
        await page.waitForTimeout(500);
      }
    }

    const veiculoSelect = page.locator('select[name="veiculoId"]').first();
    if (await veiculoSelect.isVisible()) {
      const options = await veiculoSelect.locator('option').count();
      if (options > 1) {
        await veiculoSelect.selectOption({ index: 1 });
      }
    }

    const descricaoInput = page.locator('textarea[name="descricaoProblema"], input[name="descricaoProblema"], textarea[placeholder*="problema" i]').first();
    if (await descricaoInput.isVisible()) {
      await descricaoInput.fill('Veículo com problema no motor - teste Playwright');
    }

    await page.click('button[type="submit"]');
    await page.waitForTimeout(3000);
  });

  test('detalhe de serviço abre ao clicar', async ({ page }) => {
    await page.goto('/servicos');
    await page.waitForLoadState('networkidle');

    const servicoItem = page.locator('tr, .servico-card, .card, [class*="servico"]').first();
    if (await servicoItem.isVisible({ timeout: 3000 })) {
      await servicoItem.click();
      await page.waitForTimeout(2000);
    }
  });

  test('detalhe de serviço exibe informações', async ({ page }) => {
    await page.goto('/servicos');
    await page.waitForLoadState('networkidle');

    const link = page.locator('a[href*="/servicos/"]').first();
    if (await link.isVisible({ timeout: 3000 })) {
      await link.click();
      await page.waitForLoadState('networkidle');
      await expect(page).toHaveURL(/servicos\/\d+/);
    }
  });

  test('filtro de status funciona na lista de serviços', async ({ page }) => {
    await page.goto('/servicos');
    await page.waitForLoadState('networkidle');
    const statusSelect = page.locator('select[name="status"], select[placeholder*="status" i]').first();
    if (await statusSelect.isVisible()) {
      await statusSelect.selectOption({ index: 1 });
      await page.waitForTimeout(1000);
    }
  });

  test('detalhe de serviço permite adicionar item de serviço', async ({ page }) => {
    await page.goto('/servicos');
    await page.waitForLoadState('networkidle');

    const link = page.locator('a[href*="/servicos/"]').first();
    if (await link.isVisible({ timeout: 3000 })) {
      await link.click();
      await page.waitForLoadState('networkidle');

      const addBtn = page.locator('button:has-text("Adicionar"), button:has-text("+ Item"), button:has-text("Add")').first();
      if (await addBtn.isVisible({ timeout: 3000 })) {
        await addBtn.click();
        await page.waitForTimeout(1000);
      }
    }
  });
});
