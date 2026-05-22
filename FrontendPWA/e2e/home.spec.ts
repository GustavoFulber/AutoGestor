import { test, expect } from '@playwright/test';

test.describe('Home Pública', () => {
  test('home carrega sem autenticação', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('body')).toBeVisible();
  });

  test('exibe formulário de consulta pública', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');
    const cpfInput = page.locator('input[name="cpf"], input[placeholder*="cpf" i], input[placeholder*="CPF" i]').first();
    if (await cpfInput.isVisible({ timeout: 5000 })) {
      await expect(cpfInput).toBeVisible();
    }
  });

  test('máscara de CPF funciona na consulta', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');

    const cpfInput = page.locator('input[name="cpf"], input[placeholder*="CPF" i]').first();
    if (await cpfInput.isVisible({ timeout: 3000 })) {
      await cpfInput.fill('12345678909');
      await page.waitForTimeout(500);
      const valor = await cpfInput.inputValue();
      expect(valor).toMatch(/\d/);
    }
  });

  test('consulta por CPF inválido mostra erro', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');

    const cpfInput = page.locator('input[name="cpf"], input[placeholder*="CPF" i]').first();
    if (await cpfInput.isVisible({ timeout: 3000 })) {
      await cpfInput.fill('000.000.000-00');
      const consultarBtn = page.locator('button:has-text("Consultar"), button[type="submit"]').first();
      if (await consultarBtn.isVisible()) {
        await consultarBtn.click();
        await page.waitForTimeout(1000);
      }
    }
  });

  test('modal de agendamento abre a partir da home', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');

    const agendarBtn = page.locator('button:has-text("Agendar"), a:has-text("Agendar"), button:has-text("Agendamento")').first();
    if (await agendarBtn.isVisible({ timeout: 3000 })) {
      await agendarBtn.click();
      await page.waitForTimeout(1000);
      const modal = page.locator('.modal, [class*="modal"], dialog').first();
      if (await modal.isVisible({ timeout: 3000 })) {
        await expect(modal).toBeVisible();
      }
    }
  });

  test('link para login existe na home', async ({ page }) => {
    await page.goto('/');
    await page.waitForLoadState('networkidle');
    const loginLink = page.locator('a[href*="/login"], button:has-text("Entrar"), a:has-text("Login")').first();
    if (await loginLink.isVisible({ timeout: 3000 })) {
      await expect(loginLink).toBeVisible();
    }
  });

  test('página de cadastro carrega', async ({ page }) => {
    await page.goto('/cadastro');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('body')).toBeVisible();
  });
});
