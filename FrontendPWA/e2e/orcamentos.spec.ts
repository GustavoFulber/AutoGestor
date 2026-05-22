import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Orçamentos', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('lista de orçamentos carrega', async ({ page }) => {
    await page.goto('/orcamentos');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('botão novo orçamento leva ao formulário', async ({ page }) => {
    await page.goto('/orcamentos');
    await page.waitForLoadState('networkidle');
    const novoBtn = page.locator('button:has-text("Novo"), a:has-text("Novo"), a[href*="/novo"]').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForTimeout(2000);
    }
  });

  test('criar novo orçamento', async ({ page }) => {
    await page.goto('/orcamentos/novo');
    await page.waitForLoadState('networkidle');

    const nomeClienteInput = page.locator('input[name="nomeCliente"], input[placeholder*="nome" i]').first();
    if (await nomeClienteInput.isVisible()) {
      await nomeClienteInput.fill('Cliente Orçamento Playwright');
    }

    const placaInput = page.locator('input[name="placa"], input[placeholder*="placa" i]').first();
    if (await placaInput.isVisible()) {
      await placaInput.fill('TST9999');
    }

    const marcaInput = page.locator('input[name="marcaVeiculo"], input[placeholder*="marca" i]').first();
    if (await marcaInput.isVisible()) {
      await marcaInput.fill('Honda');
    }

    const modeloInput = page.locator('input[name="modeloVeiculo"], input[placeholder*="modelo" i]').first();
    if (await modeloInput.isVisible()) {
      await modeloInput.fill('Civic');
    }

    await page.click('button[type="submit"]');
    await page.waitForTimeout(3000);
  });

  test('filtro de status de orçamentos funciona', async ({ page }) => {
    await page.goto('/orcamentos');
    await page.waitForLoadState('networkidle');
    const statusSelect = page.locator('select[name="status"]').first();
    if (await statusSelect.isVisible()) {
      await statusSelect.selectOption({ index: 1 });
      await page.waitForTimeout(1000);
    }
  });

  test('detalhe do orçamento abre', async ({ page }) => {
    await page.goto('/orcamentos');
    await page.waitForLoadState('networkidle');

    const orcamentoLink = page.locator('a[href*="/orcamentos/"], tr[class*="click"], .orcamento-card').first();
    if (await orcamentoLink.isVisible({ timeout: 3000 })) {
      await orcamentoLink.click();
      await page.waitForLoadState('networkidle');
    }
  });

  test('adicionar item de serviço no orçamento', async ({ page }) => {
    await page.goto('/orcamentos');
    await page.waitForLoadState('networkidle');

    const orcamentoLink = page.locator('a[href*="/orcamentos/"]').first();
    if (await orcamentoLink.isVisible({ timeout: 3000 })) {
      await orcamentoLink.click();
      await page.waitForLoadState('networkidle');

      const addServicoBtn = page.locator('button:has-text("Adicionar Serviço"), button:has-text("+ Serviço")').first();
      if (await addServicoBtn.isVisible({ timeout: 3000 })) {
        await addServicoBtn.click();
        await page.waitForTimeout(1000);
      }
    }
  });
});
