#!/usr/bin/env python3
"""Validación estática de estructura; no compila WPF ni sustituye pruebas Windows."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parents[1]
source = root / 'src' / 'FLIRServiceManager'
required = [
    root / 'REGLAS_DEL_PROYECTO.md', root / 'README.md',
    root / 'build.ps1', root / 'build.cmd',
    source / 'FLIRServiceManager.csproj',
    source / 'App.xaml', source / 'App.xaml.cs',
    source / 'MainWindow.xaml', source / 'MainWindow.xaml.cs',
    source / 'Views' / 'StartupWizardWindow.xaml',
    source / 'Views' / 'StartupWizardWindow.xaml.cs',
    source / 'Models' / 'LaunchMode.cs',
    source / 'Models' / 'ManagedHost.cs',
    source / 'Models' / 'ServiceRecord.cs',
    source / 'Infrastructure' / 'HostRepository.cs',
    source / 'Infrastructure' / 'PowerShellServiceQuery.cs',
    source / 'Validation' / 'HostValidator.cs',
]
for f in required:
    assert f.exists(), f'Falta: {f}'

for xaml in source.rglob('*.xaml'):
    ET.parse(xaml)
    csharp_file = Path(str(xaml) + '.cs')
    if not csharp_file.exists():
        continue
    xml = xaml.read_text(encoding='utf-8')
    code = csharp_file.read_text(encoding='utf-8')
    for handler in re.findall(r'\b(?:Click|SelectionChanged|TextChanged|Checked)="(\w+)"', xml):
        assert re.search(r'\b' + re.escape(handler) + r'\s*\(', code), (
            f'Falta handler {handler} para {xaml.name}'
        )

app = (source / 'App.xaml.cs').read_text(encoding='utf-8')
repo = (source / 'Infrastructure' / 'HostRepository.cs').read_text(encoding='utf-8')
query = (source / 'Infrastructure' / 'PowerShellServiceQuery.cs').read_text(encoding='utf-8')
assert 'StartupWizardWindow' in app and 'ShowDialog()' in app
assert 'inventory-physical.json' in repo and 'inventory-virtual.json' in repo
assert 'PhysicalServer && list.Count != 1' in repo
assert 'VirtualizedServers' in repo and 'HostValidator.IsValidIpv4' in repo
assert not re.search(r'\b(?:Start-Service|Stop-Service|Restart-Service|Restart-Computer)\b', query)
assert 'Invoke-Command' in query and 'Get-CimInstance' in query
print(f'OK: {len(required)} archivos esenciales, XAML parseable y handlers presentes.')
print('NOTA: compilación WPF y pruebas WinRM requieren Windows con .NET 10.')
