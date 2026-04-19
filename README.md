Configuration
```
<?xml version="1.0" encoding="utf-8"?>
<RoleToggleConfiguration xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <Toggles>
    <DutyToggleEntry>
      <DisplayName>Хелпер</DisplayName>
      <EnabledGroup>helper</EnabledGroup>
      <DisabledGroup>helperoff</DisabledGroup>
    </DutyToggleEntry>
    <DutyToggleEntry>
      <DisplayName>Модератор</DisplayName>
      <EnabledGroup>mod</EnabledGroup>
      <DisabledGroup>modoff</DisabledGroup>
    </DutyToggleEntry>
    <DutyToggleEntry>
      <DisplayName>Администратор</DisplayName>
      <EnabledGroup>admin</EnabledGroup>
      <DisabledGroup>adminoff</DisabledGroup>
    </DutyToggleEntry>
  </Toggles>
  <NotFoundMessage>У вас нет ни одной группы, которую можно переключить через duty.</NotFoundMessage>
  <EnabledMessage>{1} включил права: {0}</EnabledMessage>
  <DisabledMessage>{1} выключил права: {0}</DisabledMessage>
</RoleToggleConfiguration>
```
