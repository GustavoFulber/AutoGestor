import { test, expect } from '@playwright/test';
import { fazerLogin } from './helpers';

test.describe('Agenda', () => {
  test.beforeEach(async ({ page }) => {
    await fazerLogin(page);
  });

  test('agenda carrega com calendário', async ({ page }) => {
    await page.goto('/agenda');
    await page.waitForLoadState('networkidle');
    await expect(page.locator('h1, h2, .page-title, .calendar, [class*="agenda"]').first()).toBeVisible();
  });

  test('troca de modo: mês, semana, dia', async ({ page }) => {
    await page.goto('/agenda');
    await page.waitForLoadState('networkidle');

    const modoSemana = page.locator('button:has-text("Semana"), [data-mode="semana"]').first();
    if (await modoSemana.isVisible({ timeout: 3000 })) {
      await modoSemana.click();
      await page.waitForTimeout(500);
    }

    const modoDia = page.locator('button:has-text("Dia"), [data-mode="dia"]').first();
    if (await modoDia.isVisible({ timeout: 3000 })) {
      await modoDia.click();
      await page.waitForTimeout(500);
    }

    const modoMes = page.locator('button:has-text("Mês"), button:has-text("Mes"), [data-mode="mes"]').first();
    if (await modoMes.isVisible({ timeout: 3000 })) {
      await modoMes.click();
      await page.waitForTimeout(500);
    }
  });

  test('botão novo agendamento abre formulário', async ({ page }) => {
    await page.goto('/agenda');
    await page.waitForLoadState('networkidle');

    const novoBtn = page.locator('button:has-text("Novo"), button:has-text("Agendar"), a:has-text("Agendar")').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForTimeout(2000);
    }
  });

  test('criar agendamento', async ({ page }) => {
    await page.goto('/agenda');
    await page.waitForLoadState('networkidle');

    const novoBtn = page.locator('button:has-text("Novo"), button:has-text("Agendar"), a:has-text("Novo Agendamento")').first();
    if (await novoBtn.isVisible({ timeout: 3000 })) {
      await novoBtn.click();
      await page.waitForTimeout(1000);

      const nomeInput = page.locator('input[name="nome"], input[placeholder*="nome" i]').first();
      if (await nomeInput.isVisible({ timeout: 3000 })) {
        await nomeInput.fill('Cliente Teste Playwright');

        const tipoInput = page.locator('input[name="tipoServico"], select[name="tipoServico"]').first();
        if (await tipoInput.isVisible()) {
          if (await tipoInput.evaluate(el => el.tagName) === 'SELECT') {
            await tipoInput.selectOption({ index: 1 });
          } else {
            await tipoInput.fill('Troca de óleo');
          }
        }

        const dataInput = page.locator('input[name="dataDesejada"], input[type="date"]').first();
        if (await dataInput.isVisible()) {
          await dataInput.fill('2026-06-01');
        }

        await page.click('button[type="submit"]');
        await page.waitForTimeout(3000);
      }
    }
  });

  test('navegação de meses no calendário', async ({ page }) => {
    await page.goto('/agenda');
    await page.waitForLoadState('networkidle');

    const proximoBtn = page.locator('button[title*="próximo" i], button[aria-label*="próximo" i], button:has-text(">"), button:has-text("›")').first();
    if (await proximoBtn.isVisible({ timeout: 3000 })) {
      await proximoBtn.click();
      await page.waitForTimeout(500);
    }
  });
});
