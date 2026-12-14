"""Convert HKO text tables to month starts and solar-term dates (UTC+8)."""
from pathlib import Path
from datetime import date, timedelta
import re, urllib.request
d = Path('.build/calendar')
d.mkdir(parents=True, exist_ok=True)
prev, day, month = date(2025,12,31), 12, 11
out = ['20251220,11,0']
terms = []
for year in range(2026,2036):
    file = d / f'{year}.txt'
    if not file.exists():
        urllib.request.urlretrieve(f'https://www.hko.gov.hk/en/gts/time/calendar/text/files/T{year}e.txt', file)
    current = []
    for line in file.read_text('ascii',errors='replace').splitlines():
        if not line.startswith(f'{year}/'): continue
        when = date(*map(int,line.split()[0].split('/')))
        assert prev+timedelta(days=1)==when
        prev = when
        lunar = line[18:42].strip()
        if 'Month' in lunar:
            m = int(re.match(r'\d+',lunar)[0])
            assert m in (month,month%12+1) and day in (29,30)
            out.append(f'{when:%Y%m%d},{m},{int(month==m)}')
            month, day = m, 1
        else:
            day += 1
            assert int(lunar)==day
        term = line[57:].strip()
        if term:
            current.append(term)
            out.append(f'{when:%Y%m%d},0,{len(current)}')
    assert len(current)==24 and prev==date(year,12,31)
    if terms: assert terms==current
    terms=current
Path('assets/dates.csv').write_text('\n'.join(out)+'\n', encoding='ascii')
print('HKO verified through',prev,'entries',len(out))
