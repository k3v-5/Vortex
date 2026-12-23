import { VortexStatusBadge } from '../../components/vortex';

export const getStatusBadge = (status: string) => {
  switch (status) {
    case 'ABIERTA':
      return <VortexStatusBadge status="PENDING" labelOverride="Abierta" />;
    case 'EN_PROCESO':
      return <VortexStatusBadge status="ACTIVE" labelOverride="En Proceso" />;
    case 'PENDIENTE_AUTORIZACION':
      return <VortexStatusBadge status="WARNING" labelOverride="Pendiente de Autorización" />;
    case 'COMPLETADA':
      return <VortexStatusBadge status="COMPLETED" labelOverride="Completada" />;
    case 'CANCELADA':
      return <VortexStatusBadge status="REJECTED" labelOverride="Cancelada" />;
    default:
      return <VortexStatusBadge status="DRAFT" labelOverride={status} />;
  }
};

export const getOrderTypeBadge = (orderType: string) => {
  switch (orderType) {
    case 'PREVENTIVO':
      return <VortexStatusBadge status="INFO" labelOverride="Preventivo" />;
    case 'CORRECTIVO':
      return <VortexStatusBadge status="WARNING" labelOverride="Correctivo" />;
    case 'AUXILIO_VIAL':
      return <VortexStatusBadge status="CRITICAL" labelOverride="Roadside Assistance" />;
    default:
      return <VortexStatusBadge status="DRAFT" labelOverride={orderType} />;
  }
};
