import React, { useMemo } from 'react'
import { IDataSource } from 'ushell-modulebase'
import {
  Button,
  CurrencyInput,
  DataSourceWizard,
  EmptyState,
  FormField,
  IbanInput,
  PeriodInput,
  Select,
  Stepper,
  TextInput,
  Wizard,
  WizardProgress,
  WizardStep,
  validateIban,
} from 'ushell-common-components'
import Section from '../components/Section'
import { ShowcasePageProps } from '../widgets/ShowcaseWidget'

const start = {
  name: '',
  nationality: 'eu',
  permit: '',
  salary: null,
  valid: { from: null, to: null },
  iban: '',
}

const steps: WizardStep[] = [
  {
    id: 'person',
    title: 'Person',
    fields: ['name', 'nationality'],
    validate: (v) => ({ name: v.name ? null : 'Enter a name' }),
    render: (w) => (
      <div className='grid grid-cols-1 gap-4 md:grid-cols-2'>
        <FormField label='Name' required error={w.errorOf('name')}>
          <TextInput {...w.bind('name')} />
        </FormField>
        <FormField label='Nationality' description='"Other" needs one more step'>
          <Select
            {...w.bind('nationality')}
            options={[
              { value: 'eu', label: 'EU' },
              { value: 'other', label: 'Other' },
            ]}
          />
        </FormField>
      </div>
    ),
  },
  {
    id: 'permit',
    title: 'Work permit',
    fields: ['permit'],
    when: (v) => v.nationality == 'other',
    validate: (v) => ({ permit: v.permit ? null : 'Enter the number of the permit' }),
    render: (w) => (
      <FormField label='Number' required error={w.errorOf('permit')} className='max-w-md'>
        <TextInput {...w.bind('permit')} />
      </FormField>
    ),
  },
  {
    id: 'contract',
    title: 'Contract',
    fields: ['salary', 'valid'],
    validate: (v) => ({
      salary: v.salary ? null : 'Enter the salary',
      valid: v.valid?.from ? null : 'Enter the start',
    }),
    render: (w) => (
      <div className='grid grid-cols-1 gap-4 md:grid-cols-2'>
        <FormField label='Salary' required error={w.errorOf('salary')}>
          <CurrencyInput {...w.bind('salary')} />
        </FormField>
        <FormField label='Valid' required error={w.errorOf('valid')}>
          <PeriodInput {...w.bind('valid')} />
        </FormField>
      </div>
    ),
    summaryItems: (v) => [
      { label: 'Salary', value: v.salary },
      { label: 'Valid from', value: v.valid?.from },
    ],
  },
  {
    id: 'bank',
    title: 'Bank account',
    fields: ['iban'],
    optional: true,
    validate: (v) => ({ iban: v.iban ? validateIban(v.iban) : 'Enter the IBAN or skip this step' }),
    render: (w) => (
      <FormField label='IBAN' error={w.errorOf('iban')} className='max-w-md'>
        <IbanInput {...w.bind('iban')} />
      </FormField>
    ),
  },
  { id: 'check', title: 'Check', summary: true },
]

/** Wizard with the progress in the unit of work, and one for a record of the depot module. */
const WizardPage: React.FC<ShowcasePageProps> = ({ host, state }) => {
  const persons: IDataSource | null = useMemo(() => host?.tryGetDataSource('Person') ?? null, [host])
  // the first text fields of the schema: the showcase does not depend on the depot model
  const names: string[] = useMemo(
    () =>
      (persons?.entitySchema?.fields ?? [])
        .filter((f) => !f.dbGeneratedIdentity && !f.systemInternal)
        .map((f) => f.name),
    [persons],
  )

  const storeProgress = (wizard: WizardProgress | null) => {
    if (!state || !host) return
    state.unitOfWork = { ...state.unitOfWork, wizard }
    host.populateChangedState(state)
  }

  return (
    <>
      <h1 className='text-lg font-semibold'>Wizard</h1>
      <Section
        title='Hire an employee'
        components={['Wizard', 'WizardStep', 'WizardProgress']}
        description='Checks every step, shows a step only when it is needed and ends with a summary. The progress is part of the unit of work: enter something, open another page and come back.'
      >
        <Wizard
          steps={steps}
          initialValues={start}
          initialProgress={state?.unitOfWork?.wizard}
          onProgressChange={storeProgress}
          finishedContent={(wizard) => (
            <EmptyState
              title={`${wizard.values.name} can start`}
              description='Nothing was saved, this is only an example.'
              actions={<Button onClick={wizard.reset}>Next person</Button>}
            />
          )}
        />
      </Section>
      {persons && names.length > 1 && (
        <Section
          title='Record of a FUSE-fx repository'
          components={['DataSourceWizard']}
          description='Persons of the depot module: the steps only name fields, everything else comes from the schema. "Create" really saves a person.'
        >
          <DataSourceWizard
            dataSource={persons}
            dataSourceManager={host}
            steps={[
              { id: 'first', title: 'Person', fields: names.slice(0, 4) },
              ...(names.length > 4
                ? [{ id: 'more', title: 'More', fields: names.slice(4) }]
                : []),
              { id: 'check', title: 'Check', summary: true },
            ]}
            labels={{ finish: 'Create' }}
            finishedContent={(wizard) => <Button onClick={wizard.reset}>Create another one</Button>}
          />
        </Section>
      )}
      <Section
        title='Progress of a process'
        components={['Stepper']}
        description='Without a wizard, e.g. for an approval.'
      >
        <Stepper
          current='hr'
          steps={[
            { id: 'request', label: 'Request', description: '12 Dec', state: 'done' },
            { id: 'manager', label: 'Manager', description: 'Not needed', state: 'skipped' },
            { id: 'hr', label: 'HR', description: 'Since yesterday' },
            { id: 'done', label: 'Approved' },
          ]}
        />
      </Section>
    </>
  )
}

export default WizardPage
