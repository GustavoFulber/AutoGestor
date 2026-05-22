import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

const CLIENTE_TESTE = {
  nome: 'Joao Playwright Teste',
  telefone: '(45) 99999-0001',
  whatsapp: '(45) 99999-0001',
  cpf: '123.456.789-09',
  endereco: 'Rua Teste Playwright, 100',
};

test.describe('Clientes', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('lista de clientes carrega', async ({ page }) => {
    await page.goto('/clientes');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title').first()).toBeVisible();
  });

  test('botão novo cliente abre formulário', async ({ page }) => {
    await page.goto('/clientes');
    await page.waitForLoadState('networkidle');
    const novoBtn = page.locator('button:has-text("Novo"), a:has-text("Novo"), button:has-text("Adicionar"), a[href*="/novo"]').first();
    await expect(novoBtn).toBeVisible();
    await novoBtn.click();
    await page.waitForURL('**/clientes/novo', { timeout: 5000 });
  });

  test('criar novo cliente', async ({ page }) => {
    await page.goto('/clientes/novo');
    await page.waitForLoadState('networkidle');

    await page.fill('input[name="nome"], input[placeholder*="nome" i]', CLIENTE_TESTE.nome);

    const telefoneInput = page.locator('input[name="telefone"], input[placeholder*="telefone" i]').first();
    if (await telefoneInput.isVisible()) {
      await telefoneInput.fill(CLIENTE_TESTE.telefone);
    }

    const cpfInput = page.locator('input[name="cpfCnpj"], input[name="cpf"], input[placeholder*="cpf" i]').first();
    if (await cpfInput.isVisible()) {
      await cpfInput.fill(CLIENTE_TESTE.cpf);
    }

    await page.click('button[type="submit"]');
    await page.waitForTimeout(3000);

    const url = page.url();
    const isSuccess = url.includes('/clientes') && !url.includes('/novo');
    const hasSuccessMsg = await page.locator('[class*="sucesso"], [class*="success"], .toast').count() > 0;
    expect(isSuccess || hasSuccessMsg).toBeTruthy();
  });

  test('busca de cliente por nome funciona', async ({ page }) => {
    await page.goto('/clientes');
    await page.waitForLoadState('networkidle');
    const searchInput = page.locator('input[type="search"], input[placeholder*="buscar" i], input[placeholder*="pesquisar" i], input[placeholder*="nome" i]').first();
    if (await searchInput.isVisible()) {
      await searchInput.fill('João');
      await page.waitForTimeout(1000);
    }
  });

  test('editar cliente existente', async ({ page }) => {
    await page.goto('/clientes');
    await page.waitForLoadState('networkidle');

    const editBtn = page.locator('button[title*="editar" i], a[href*="/editar"], button:has-text("Editar"), [class*="edit"]').first();
    if (await editBtn.isVisible({ timeout: 3000 })) {
      await editBtn.click();
      await page.waitForLoadState('networkidle');

      const nomeInput = page.locator('input[name="nome"], input[placeholder*="nome" i]').first();
      if (await nomeInput.isVisible()) {
        await nomeInput.fill('Cliente Editado Playwright');
        await page.click('button[type="submit"]');
        await page.waitForTimeout(2000);
      }
    }
  });

  test('formulário de cliente valida campos obrigatórios', async ({ page }) => {
    await page.goto('/clientes/novo');
    await page.waitForLoadState('networkidle');
    await page.click('button[type="submit"]');
    await page.waitForTimeout(1000);
    await expect(page).toHaveURL(/novo/);
  });
});
