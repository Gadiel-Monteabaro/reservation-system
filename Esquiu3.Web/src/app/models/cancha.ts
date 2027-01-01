export interface Cancha {
  id: number;
  nombre: string;
  superficie: string;
  descripcion: string;
  estado: string; // 'disponible' | 'mantenimiento'
  tipo: number;
  tipo_nombre: string;
  cantidad_jugadores: number;
}

export interface BloqueOcupado {
  hora_inicio: string;
  hora_fin: string;
  estado: 'pendiente' | 'confirmada' | 'finalizada';
}

export interface Disponibilidad {
  id_cancha: number;
  fecha: string;
  estado_cancha: string;
  ocupados: BloqueOcupado[];
}
