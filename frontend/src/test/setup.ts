import '@testing-library/jest-dom/vitest';
import { vi } from 'vitest';
import React, { ReactNode } from 'react';

// Default mock for usePermissions across component tests
vi.mock('../hooks/usePermissions', () => {
  const ReactActual = require('react');
  return {
    ScreenPermissionContext: ReactActual.createContext({
      screenKey: 'TestScreen',
      permissions: {
        canView: true,
        canCreate: true,
        canUpdate: true,
        canDelete: true,
        canExport: true,
        canExecute: true,
        isSuperAdmin: true,
      },
    }),
    useScreenPermissionContext: () => null,
    usePermissions: () => ({
      canView: true,
      canCreate: true,
      canUpdate: true,
      canDelete: true,
      canExport: true,
      canExecute: true,
      isSuperAdmin: true,
    }),
  };
});

// Default mock for useAuth across component tests
vi.mock('../contexts/AuthContext', () => ({
  useAuth: () => ({
    user: {
      userId: 1,
      username: 'test.admin',
      fullName: 'Test Administrator',
      role: 'SUPER_ADMIN',
      companyId: 1,
      isSuperAdmin: true,
    },
    isAuthenticated: true,
    isLoading: false,
    login: vi.fn(),
    logout: vi.fn(),
    activeCompanyId: 1,
    availableCompanies: [{ id: 1, name: 'Empresa Demo VorTest' }],
    permissions: {},
    switchCompany: vi.fn(),
    refreshSession: vi.fn().mockResolvedValue(true),
  }),
  AuthProvider: ({ children }: { children: ReactNode }) => React.createElement(React.Fragment, null, children),
}));
