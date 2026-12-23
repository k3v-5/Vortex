import { VortexStatusBadge } from '../../components/vortex';

export const getStatusBadge = (status: string) => {
  switch (status) {
    case 'BORRADOR':
      return <VortexStatusBadge status="DRAFT" labelOverride="Borrador" />;
    case 'PENDIENTE_AUTORIZACION':
      return <VortexStatusBadge status="WARNING" labelOverride="Pendiente de Autorización" />;
    case 'AUTORIZADA':
      return <VortexStatusBadge status="APPROVED" labelOverride="Autorizada" />;
    case 'RECIBIDA':
      return <VortexStatusBadge status="COMPLETED" labelOverride="Recibida" />;
    case 'CANCELADA':
      return <VortexStatusBadge status="REJECTED" labelOverride="Cancelada" />;
    default:
      return <VortexStatusBadge status="DRAFT" labelOverride={status} />;
  }
};

export const PURCHASE_ORDER_TABS = [
  { id: 'ALL', label: 'Todas las Órdenes' },
  { id: 'BORRADOR', label: 'Borrador' },
  { id: 'PENDIENTE_AUTORIZACION', label: 'Pendiente de Autorización' },
  { id: 'AUTORIZADA', label: 'Autorizada' },
  { id: 'RECIBIDA', label: 'Recibida' },
  { id: 'CANCELADA', label: 'Cancelada' },
];
