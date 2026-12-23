import React from 'react';
import { VortexStatusBadge } from '../../components/vortex';
import type { FreightOrderStatus, FreightCargoType } from '../../types/modular-engine';

export const statusFilterOptions = [
  { value: 'Todos', label: 'Todos los Estatus' },
  { value: 'Borrador', label: 'Borrador' },
  { value: 'ConfirmadoPendienteAsignar', label: 'Confirmado / Pendiente Asignar' },
  { value: 'AsignadoEnDespacho', label: 'Asignado en Despacho' },
  { value: 'EnTransito', label: 'En Tránsito' },
  { value: 'EntregadoPendienteFacturar', label: 'Entregado / Por Facturar' },
  { value: 'Facturado', label: 'Facturado CFDI' },
  { value: 'Cancelado', label: 'Cancelado' },
];

export const cargoTypeOptions = [
  { value: 'GeneralSeca', label: 'Carga General Seca' },
  { value: 'Refrigerada', label: 'Carga Refrigerada / Cadena de Frío' },
  { value: 'PeligrosaHazMat', label: 'Peligrosa (HAZMAT NOM-002)' },
  { value: 'ContenedorMaritimo', label: 'Contenedor Marítimo' },
  { value: 'GranelSolido', label: 'Granel Sólido' },
  { value: 'CisternaLiquidos', label: 'Cisterna Líquidos' },
];

export function getStatusBadge(status: FreightOrderStatus | number | string): React.ReactElement {
  const s = String(status);
  switch (s) {
    case 'Borrador':
    case '1':
      return <VortexStatusBadge status="neutral">Borrador</VortexStatusBadge>;
    case 'ConfirmadoPendienteAsignar':
    case '2':
      return <VortexStatusBadge status="warn">Confirmado / Por Asignar</VortexStatusBadge>;
    case 'AsignadoEnDespacho':
    case '3':
      return <VortexStatusBadge status="cryo">Asignado en Despacho</VortexStatusBadge>;
    case 'EnTransito':
    case '4':
      return <VortexStatusBadge status="cryo">En Tránsito</VortexStatusBadge>;
    case 'EntregadoPendienteFacturar':
    case '5':
      return <VortexStatusBadge status="warn">Entregado / Por Facturar</VortexStatusBadge>;
    case 'Facturado':
    case '6':
      return <VortexStatusBadge status="ok">Facturado CFDI</VortexStatusBadge>;
    case 'Cancelado':
    case '7':
      return <VortexStatusBadge status="crit">Cancelado</VortexStatusBadge>;
    default:
      return <VortexStatusBadge status="neutral">{s}</VortexStatusBadge>;
  }
}

export function getCargoTypeBadge(cargo: FreightCargoType | number | string): React.ReactElement {
  const c = String(cargo);
  if (c.includes('HazMat') || c === '3') {
    return <VortexStatusBadge status="crit">Peligrosa HazMat</VortexStatusBadge>;
  }
  if (c.includes('Refrigerada') || c === '2') {
    return <VortexStatusBadge status="cryo">Refrigerada</VortexStatusBadge>;
  }
  if (c.includes('Contenedor') || c === '4') {
    return <VortexStatusBadge status="cryo">Contenedor Marítimo</VortexStatusBadge>;
  }
  return <VortexStatusBadge status="neutral">Carga General Seca</VortexStatusBadge>;
}
