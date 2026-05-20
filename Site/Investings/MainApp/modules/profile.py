from django.shortcuts import render
from django.contrib.auth.decorators import login_required
import datetime as dt
import requests
import pyinvesting as pi
@login_required(login_url="login/")
def Profile(request):
    #bfg = cbr.get_key_rate("2017-09-13", "2017-09-14").head()
    print(requests.get('https://www.investing.com').status_code)
    bfg = pi.search.Search()
    bfg.tickers("Apple")
    #help(pi.search)
    return render(request, 'htmls/profile.html', {'time' : dt.datetime.now})
@login_required(login_url="login/")
def History(request):
    return render(request, 'htmls/history.html')