import { LucideIcon, Layers, ShieldCheck, Sliders, Bell, Activity, Settings, Users, Lock } from 'lucide-react';
export type {
  SystemAdministrationKpisDto,
  SystemModuleItemDto,
  SecurityProfileRoleDto,
  ScreenPonderationWeightDto,
  SystemBroadcastNoticeDto,
  TechnicalDocumentationDto,
  PageVisitAuditLogDto,
  CompanyConfigurationParameterDto,
  WorkflowActiveValidationRuleDto,
  StatusColorPaletteSchemeDto,
  CreateSystemModuleCommand,
  CreateSecurityProfileCommand,
  CreateScreenPonderationCommand,
  CreateBroadcastNoticeCommand,
  CreateTechnicalDocumentationCommand,
  CreateStatusColorCommand,
  PasswordRecoveryRequestCommand,
} from '../../types/modular-engine';

export interface SystemAdminTab {
  id: string;
  label: string;
  icon: LucideIcon;
}

export const SYSTEM_ADMIN_TABS: SystemAdminTab[] = [
  { id: 'usuarios_rbac', label: 'Usuarios & Accesos', icon: Users },
  { id: 'matriz_rbac', label: 'Matriz de Permisos RBAC', icon: Lock },
  { id: 'perfiles_seguridad', label: 'Perfiles Operativos', icon: ShieldCheck },
  { id: 'jerarquia_modulos', label: 'Jerarquía de Módulos', icon: Layers },
  { id: 'ponderacion_pantallas', label: 'Ponderación & Criticidad', icon: Sliders },
  { id: 'avisos_inicio', label: 'Avisos & Comunicados', icon: Bell },
  { id: 'auditoria_visitas', label: 'Auditoría de Navegación', icon: Activity },
  { id: 'configuracion_reglas', label: 'Reglas & Parámetros', icon: Settings },
];

export interface SystemAdministrationAndAccessControlViewProps {
  companyId?: number;
}
