import {
  ChangeDetectorRef,
  Component,
  Input,
  Output,
  EventEmitter,
  OnChanges,
  SimpleChanges,
  PLATFORM_ID,
  Inject,
} from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { PixResponse } from '../../core/services/pix.service';

@Component({
  selector: 'app-pix-modal',
  templateUrl: './pix-modal.component.html',
  styleUrls: ['./pix-modal.component.scss'],
  standalone: true,
  imports: [CommonModule],
})
export class PixModalComponent implements OnChanges {
  @Input() pixData: PixResponse | null = null;
  @Input() visible = false;
  @Output() fechar = new EventEmitter<void>();

  qrCodeUrl = '';
  copiado = false;
  erroCopia = false;

  constructor(
    @Inject(PLATFORM_ID) private platformId: object,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['visible']?.currentValue === true && this.pixData) {
      this.copiado = false;
      this.erroCopia = false;
      this.gerarQrCode();
    }
    if (changes['pixData']?.currentValue && this.visible) {
      this.corarQrCode();
    }
  }

  private async gerarQrCode(): Promise<void> {
    if (!isPlatformBrowser(this.platformId) || !this.pixData?.pixCopiaECola) return;
    await this.corarQrCode();
  }

  private async corarQrCode(): Promise<void> {
    if (!this.pixData?.pixCopiaECola) return;
    try {
      const QRCode = await import('qrcode');
      this.qrCodeUrl = await QRCode.toDataURL(this.pixData.pixCopiaECola, {
        width: 256,
        margin: 2,
        errorCorrectionLevel: 'M',
        color: { dark: '#000000', light: '#ffffff' },
      });
    } catch {
      this.qrCodeUrl = '';
    }
    this.cdr.markForCheck();
  }

  async copiarCodigo(): Promise<void> {
    if (!this.pixData?.pixCopiaECola) return;
    this.copiado = false;
    this.erroCopia = false;
    try {
      await navigator.clipboard.writeText(this.pixData.pixCopiaECola);
      this.copiado = true;
      setTimeout(() => (this.copiado = false), 3000);
    } catch {
      this.erroCopia = true;
    }
  }

  compartilharWhatsApp(): void {
    if (!this.pixData) return;
    const numero = (this.pixData.whatsAppCliente ?? '').replace(/\D/g, '');
    const valorFormatado = this.pixData.valor.toLocaleString('pt-BR', {
      style: 'currency',
      currency: 'BRL',
    });
    const msg =
      `Olá, tudo bem?\n\n` +
      `Segue o Pix para pagamento referente a ${this.pixData.descricao}.\n\n` +
      `Valor: ${valorFormatado}\n\n` +
      `Pix Copia e Cola:\n${this.pixData.pixCopiaECola}\n\n` +
      `Após o pagamento, envie o comprovante por favor.`;

    const url = numero
      ? `https://wa.me/${numero}?text=${encodeURIComponent(msg)}`
      : `https://wa.me/?text=${encodeURIComponent(msg)}`;
    window.open(url, '_blank');
  }

  close(): void {
    this.fechar.emit();
  }
}
