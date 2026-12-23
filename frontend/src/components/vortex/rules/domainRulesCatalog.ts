import { BusinessRuleItem } from './types';
import { fleetRules, workshopRules } from './domainRulesFleetWorkshop';
import { billingRules, fuelRules } from './domainRulesBillingFuel';
import { payrollRules, treasuryRules } from './domainRulesPayrollTreasury';
import {
  commercialRules,
  masterRules,
  executiveRules,
} from './domainRulesCommercialMasterExecutive';

export const DOMAIN_RULES: Record<string, BusinessRuleItem[]> = {
  Fleet: fleetRules,
  Workshop: workshopRules,
  Billing: billingRules,
  Fuel: fuelRules,
  Payroll: payrollRules,
  Treasury: treasuryRules,
  Commercial: commercialRules,
  Master: masterRules,
  Executive: executiveRules,
};
