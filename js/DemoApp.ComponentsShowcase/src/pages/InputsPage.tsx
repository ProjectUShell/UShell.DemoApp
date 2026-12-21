import React, { useState } from 'react'
import {
  InputField,
  DropdownSelect,
  DropdownMultiSelect,
  MultiSelect,
  MultiButton,
  DropdownButton,
  SearchBar,
  Option,
  Button,
  FormField,
  TextInput,
  NumberInput,
  DateInput,
  CurrencyInput,
  PercentInput,
  IbanInput,
  TaxIdInput,
  PeriodInput,
  MonthInput,
  TimeInput,
  DurationInput,
  Select,
  Checkbox,
  Switch,
  RadioGroup,
  SplitButton,
  Tooltip,
} from 'ushell-common-components'
import Section, { DemoButton, Example, ValueView } from '../components/Section'

const countries: Option[] = [
  { label: 'Austria', value: 'AT' },
  { label: 'Belgium', value: 'BE' },
  { label: 'France', value: 'FR' },
  { label: 'Germany', value: 'DE' },
  { label: 'Italy', value: 'IT' },
  { label: 'Netherlands', value: 'NL' },
  { label: 'Spain', value: 'ES' },
  { label: 'Switzerland', value: 'CH' },
]

const InputsPage: React.FC = () => {
  const [values, setValues] = useState<{ [key: string]: any }>({
    name: 'Anna Müller',
    birthday: '1990-07-25',
    children: 2,
    salary: 4250.5,
    active: true,
    notes: '',
    id: '',
  })
  const set = (key: string) => (v: any) => setValues((old) => ({ ...old, [key]: v }))

  const [country, setCountry] = useState<Option | null>(countries[3])
  const [multiCountries, setMultiCountries] = useState<Option[]>([countries[0], countries[3]])
  const [checked, setChecked] = useState<any[]>(['FR'])
  const [searchText, setSearchText] = useState('')
  const [lastAction, setLastAction] = useState('')

  return (
    <>
      <h1 className='m-0 text-xl font-semibold'>Inputs &amp; Selection</h1>

      <DesignSystemControls />
      <BusinessInputs />

      <Section
        title='InputField'
        components={['InputField']}
        description="One field for every FUSE field type ('inputType'); validation, units and decimals included."
      >
        <div className='grid grid-cols-1 gap-3 md:grid-cols-2'>
          <InputField label='Name' inputType='string' required initialValue={values.name} onValueChange={set('name')} />
          <InputField label='Birthday' inputType='DateTime' initialValue={values.birthday} onValueChange={set('birthday')} />
          <InputField label='Children' inputType='int32' initialValue={values.children} onValueChange={set('children')} />
          <InputField
            label='Monthly salary'
            inputType='decimal'
            unit='EUR'
            numberDecimals={2}
            initialValue={values.salary}
            onValueChange={set('salary')}
          />
          <InputField label='Active' inputType='bool' initialValue={values.active} onValueChange={set('active')} />
          <InputField label='Id' inputType='guid' initialValue={values.id} onValueChange={set('id')} />
          <InputField
            label='Notes'
            inputType='string'
            multiLine
            placeholder='multi line text'
            initialValue={values.notes}
            onValueChange={set('notes')}
          />
          <InputField label='Read only' inputType='string' readOnly initialValue='cannot be changed' onValueChange={() => {}} />
        </div>
        <ValueView value={values} />
      </Section>

      <Section
        title='Selection'
        components={['DropdownSelect', 'DropdownMultiSelect', 'MultiSelect']}
        description='Single and multiple selection with type-ahead filtering.'
      >
        <div className='grid grid-cols-1 gap-3 md:grid-cols-3'>
          <Example label='DropdownSelect'>
            <DropdownSelect options={countries} initialOption={country} onOptionSet={(o) => setCountry(o ?? null)} />
          </Example>
          <Example label='DropdownMultiSelect'>
            <DropdownMultiSelect
              options={countries}
              initialOptions={multiCountries}
              onOptionsSet={setMultiCountries}
              showSelectAllButton
            />
          </Example>
          <Example label='MultiSelect (checkboxes)'>
            <MultiSelect options={countries.slice(0, 4)} initialValues={checked} onSelectionChange={setChecked} />
          </Example>
        </div>
        <ValueView value={{ country: country?.value, multiCountries: multiCountries.map((c) => c.value), checked }} />
      </Section>

      <Section
        title='Buttons & search'
        components={['MultiButton', 'DropdownButton', 'SearchBar']}
      >
        <div className='flex flex-wrap items-start gap-6'>
          <Example label='MultiButton'>
            <MultiButton
              buttons={[
                { label: 'Save', onClick: () => setLastAction('Save') },
                { label: 'Save as draft', onClick: () => setLastAction('Save as draft') },
                { label: 'Save and close', onClick: () => setLastAction('Save and close') },
              ]}
            />
          </Example>
          <Example label='DropdownButton'>
            <DropdownButton buttonContent='More actions'>
              <div className='flex flex-col gap-1 p-2'>
                <DemoButton onClick={() => setLastAction('Export')}>Export</DemoButton>
                <DemoButton onClick={() => setLastAction('Archive')}>Archive</DemoButton>
              </div>
            </DropdownButton>
          </Example>
          <Example label='SearchBar (Enter)'>
            <SearchBar onSearch={setSearchText} />
          </Example>
        </div>
        <ValueView value={{ lastAction, searchText }} />
      </Section>
    </>
  )
}

export default InputsPage

/** the design system controls of CommonComponents 2.x (documentation: npm run demo in CommonComponents) */
const BusinessInputs = () => {
  const [v, setV] = useState<any>({
    amount: 1250.5,
    currency: 'EUR',
    rate: 0.19,
    iban: 'DE89370400440532013000',
    taxId: '86095742719',
    period: { from: '2026-01-01', to: null },
    month: '2026-12',
    start: '08:30',
    minutes: 450,
  })
  const set = (key: string) => (value: any) => setV((x: any) => ({ ...x, [key]: value }))
  return (
    <Section
      title='Business inputs'
      components={['CurrencyInput', 'PercentInput', 'IbanInput', 'TaxIdInput', 'PeriodInput', 'MonthInput', 'TimeInput', 'DurationInput']}
      description='Type freely (830, 7.5, 12/26, an IBAN with spaces); a wrong value is reported when the input is left. In module.json the field layout uses them with "valueFormat".'
    >
      <div className='grid grid-cols-1 gap-4 md:grid-cols-3'>
        <FormField label='Amount'>
          <CurrencyInput
            value={v.amount}
            onChange={set('amount')}
            currency={v.currency}
            currencies={['EUR', 'CHF', 'JPY']}
            onCurrencyChange={set('currency')}
          />
        </FormField>
        <FormField label='Tax rate' description='Stored as 0.19'>
          <PercentInput value={v.rate} onChange={set('rate')} storedAs='fraction' min={0} max={1} />
        </FormField>
        <FormField label='IBAN'>
          <IbanInput value={v.iban} onChange={set('iban')} />
        </FormField>
        <FormField label='Tax ID'>
          <TaxIdInput value={v.taxId} onChange={set('taxId')} />
        </FormField>
        <FormField label='Valid'>
          <PeriodInput value={v.period} onChange={set('period')} />
        </FormField>
        <FormField label='Payroll month'>
          <MonthInput value={v.month} onChange={set('month')} />
        </FormField>
        <FormField label='Start of work'>
          <TimeInput value={v.start} onChange={set('start')} />
        </FormField>
        <FormField label='Working time' description='Stored in minutes'>
          <DurationInput value={v.minutes} onChange={set('minutes')} />
        </FormField>
      </div>
      <ValueView value={v} />
    </Section>
  )
}

const DesignSystemControls: React.FC = () => {
  const [form, setForm] = useState<{ [key: string]: any }>({
    name: 'Anna Müller',
    salary: 4250.5,
    entry: '2024-04-01',
    country: 'DE',
    roles: ['hr'],
    active: true,
    notify: false,
    interval: 'monthly',
  })
  const set = (key: string) => (v: any) => setForm((f) => ({ ...f, [key]: v }))
  return (
    <Section
      title='Design system controls (new in 2.0)'
      components={['FormField', 'TextInput', 'NumberInput', 'DateInput', 'Select', 'Checkbox', 'Switch', 'RadioGroup', 'Button', 'SplitButton', 'Tooltip']}
      description='Built only from the design tokens: they follow look, primary color, density and dark mode of the shell (cog wheel).'
    >
      <div className='grid grid-cols-1 gap-4 md:grid-cols-3'>
        <FormField label='Name' required error={!form.name && 'Please enter a name'}>
          <TextInput value={form.name} onChange={set('name')} clearable />
        </FormField>
        <FormField label='Gross salary'>
          <NumberInput value={form.salary} onChange={set('salary')} decimals={2} unit='EUR' min={0} />
        </FormField>
        <FormField label='Entry date'>
          <DateInput value={form.entry} onChange={set('entry')} />
        </FormField>
        <FormField label='Country'>
          <Select options={countries} value={form.country} onChange={set('country')} clearable />
        </FormField>
        <FormField label='Roles'>
          <Select
            multiple
            options={[
              { value: 'hr', label: 'HR' },
              { value: 'pay', label: 'Payroll' },
              { value: 'fin', label: 'Finance' },
            ]}
            value={form.roles}
            onChange={set('roles')}
          />
        </FormField>
        <FormField label='Payment interval'>
          <RadioGroup
            orientation='horizontal'
            value={form.interval}
            onChange={set('interval')}
            options={[
              { value: 'monthly', label: 'Monthly' },
              { value: 'yearly', label: 'Yearly' },
            ]}
          />
        </FormField>
      </div>
      <div className='flex flex-wrap items-center gap-4'>
        <Checkbox label='Active' checked={form.active} onChange={set('active')} />
        <Switch label='Notifications' checked={form.notify} onChange={set('notify')} />
      </div>
      <div className='flex flex-wrap items-center gap-2'>
        <SplitButton
          variant='primary'
          label='Save'
          onClick={() => console.log('save', form)}
          items={[{ label: 'Save and close' }, { label: 'Save as copy' }]}
        />
        <Button>Cancel</Button>
        <Tooltip content='Resets the example'>
          <Button variant='subtle' onClick={() => setForm((f) => ({ ...f, name: '' }))}>
            Clear name
          </Button>
        </Tooltip>
      </div>
      <ValueView value={form} />
    </Section>
  )
}
