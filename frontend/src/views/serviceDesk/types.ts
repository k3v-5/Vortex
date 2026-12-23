export interface ServiceDeskViewProps {
  companyId?: number;
}

export interface KanbanColumnDef {
  id: string;
  label: string;
}

export const KANBAN_COLUMNS: KanbanColumnDef[] = [
  { id: 'Backlog', label: 'Backlog' },
  { id: 'ToDo', label: 'Por Hacer' },
  { id: 'InProgress', label: 'En Proceso' },
  { id: 'Testing', label: 'En Pruebas / QA' },
  { id: 'Done', label: 'Resuelto / Terminado' },
];

export const SERVICE_BROWSER_OPTIONS = [
  { value: 'brw-seguimiento-tickets', label: 'Seguimiento General de Tickets' },
  { value: 'brw-seguimiento-tickets-ti', label: 'Seguimiento de Tickets TI' },
  { value: 'workboard-ti', label: 'Tablero Operativo TI' },
  { value: 'reporte-tickets-errores', label: 'Reporte de Errores e Incidencias' },
  { value: 'brw-seguimiento-solicitudes-servicio', label: 'Seguimiento de Solicitudes de Servicio' },
  { value: 'tickets-soporte-general', label: 'Tickets de Soporte General' },
  { value: 'tickets-por-usuario', label: 'Tickets por Usuario Asignado' },
  { value: 'brw-ayuda', label: 'Base de Ayuda y Preguntas Frecuentes' },
];

export const TICKET_MODULE_OPTIONS = [
  { value: 'Trafico', label: 'Tráfico y Despacho' },
  { value: 'Facturacion', label: 'Facturación & Carta Porte' },
  { value: 'Taller', label: 'Taller y Mantenimiento' },
  { value: 'Nomina', label: 'Nómina e Incidencias' },
  { value: 'Contabilidad', label: 'Contabilidad & Pólizas' },
  { value: 'Almacen', label: 'Almacén & Inventarios' },
  { value: 'TI', label: 'Infraestructura TI / Redes' },
  { value: 'General', label: 'General' },
];

export const TICKET_PRIORITY_OPTIONS = [
  { value: 'Baja', label: 'Baja' },
  { value: 'Media', label: 'Media' },
  { value: 'Alta', label: 'Alta' },
  { value: 'CriticaSLA', label: 'Crítica SLA' },
];

export const TICKET_TYPE_OPTIONS = [
  { value: 'Incidente', label: 'Incidente (Error operativo)' },
  { value: 'PeticionServicio', label: 'Petición de Servicio' },
  { value: 'BugReport', label: 'Reporte de Bug / Falla' },
  { value: 'Mejora', label: 'Solicitud de Mejora' },
  { value: 'SoporteHardware', label: 'Soporte a Hardware / Terminal' },
];
