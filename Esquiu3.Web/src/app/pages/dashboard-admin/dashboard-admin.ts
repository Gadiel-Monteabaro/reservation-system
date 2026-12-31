import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ReservaService } from '../../services/reserva';
import { CanchaService } from '../../services/cancha';
import { Reserva } from '../../models/reserva';
import { Cancha } from '../../models/cancha';

@Component({
  selector: 'app-dashboard-admin',
  imports: [],
  templateUrl: './dashboard-admin.html',
  styleUrl: './dashboard-admin.css',
})
export class DashboardAdmin implements OnInit {
  private reservaService = inject(ReservaService);
  private canchaService = inject(CanchaService);

  reservas = signal<Reserva[]>([]);
  pendientes = signal<Reserva[]>([]);
  canchas = signal<Cancha[]>([]);
  error = signal('');

  totalReservas = computed(() => this.reservas().length);
  totalPendientes = computed(() => this.pendientes().length);
  totalCanchas = computed(() => this.canchas().length);

  // Últimos movimientos: las 8 reservas más recientes por fecha/hora
  ultimos = computed(() =>
    [...this.reservas()]
      .sort((a, b) => {
        if (a.estado === 'confirmada' && b.estado !== 'confirmada') {
          return -1;
        }

        if (a.estado !== 'confirmada' && b.estado === 'confirmada') {
          return 1;
        }

        return `${b.fecha} ${b.hora_inicio}`.localeCompare(`${a.fecha} ${a.hora_inicio}`);
      })
      .slice(0, 8),
  );

  ngOnInit(): void {
    this.canchaService.listar().subscribe((c) => this.canchas.set(c));
    this.cargar();
  }

  cargar(): void {
    this.reservaService.listar().subscribe({
      next: (data) => this.reservas.set(data),
      error: () => this.error.set('No se pudieron cargar las reservas.'),
    });
    this.reservaService.listarPendientes().subscribe({
      next: (data) => this.pendientes.set(data),
      error: (e) =>
        this.error.set(
          e.status === 403
            ? 'No tenés permiso para ver las reservas pendientes.'
            : 'No se pudieron cargar las reservas pendientes.',
        ),
    });
  }

  nombreCancha(id: number): string {
    return this.canchas().find((c) => c.id === id)?.nombre ?? `Cancha #${id}`;
  }

  confirmar(id: number): void {
    if (!confirm('¿Confirmar esta reserva?')) return;
    this.reservaService.confirmar(id).subscribe({
      next: () => this.cargar(),
      error: (e) => alert(e.error?.error ?? 'No se pudo confirmar la reserva.'),
    });
  }

  rechazar(id: number): void {
    if (!confirm('¿Rechazar (cancelar) esta reserva?')) return;
    this.reservaService.cancelar(id).subscribe({
      next: () => this.cargar(),
      error: (e) => alert(e.error?.error ?? 'No se pudo rechazar la reserva.'),
    });
  }
}
